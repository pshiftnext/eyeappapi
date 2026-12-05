using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Students.Contracts;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Students;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Students.Services;

public sealed class StudentService(
    IEyeCampDbContext dbContext,
    ICurrentUser currentUser,
    ISchoolLookup schoolLookup
)
{
    public async Task<StudentSaveResponse> CreateAsync(
        CreateStudentRequest request,
        CancellationToken cancellationToken
    )
    {
        var school = await schoolLookup.GetAsync(request.SchoolId, cancellationToken)
            ?? throw StudentExceptions.SchoolNotFound();
        if (!school.IsActive)
            throw StudentExceptions.SchoolArchived();
        var student = CreateStudent(request, school.Id);
        await EnsureNoDuplicateAsync(
            student.SchoolId,
            student.DuplicateKey,
            null,
            cancellationToken
        );
        dbContext.Students.Add(student);
        await SaveWithDuplicateHandlingAsync(cancellationToken);
        return await SaveResponseAsync(student, cancellationToken);
    }

    public async Task<PagedResult<StudentSummaryResponse>> ListAsync(
        int page,
        int pageSize,
        Guid? schoolId,
        string? @class,
        string? section,
        bool isActive,
        string? search,
        CancellationToken cancellationToken
    )
    {
        var students = dbContext
            .Students.AsNoTracking()
            .Where(student => student.IsActive == isActive);
        if (schoolId.HasValue)
            students = students.Where(student => student.SchoolId == schoolId.Value);
        if (!string.IsNullOrWhiteSpace(@class))
            students = students.Where(student => student.Class == @class.Trim());
        if (!string.IsNullOrWhiteSpace(section))
            students = students.Where(student => student.Section == section.Trim());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            students = students.Where(student =>
                student.FullName.Contains(term)
                || (student.RollNumber != null && student.RollNumber.Contains(term))
            );
        }
        var total = await students.CountAsync(cancellationToken);
        var items = await students
            .OrderBy(student => student.Class)
            .ThenBy(student => student.Section)
            .ThenBy(student => student.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(student => new StudentSummaryResponse(
                student.Id,
                student.FullName,
                student.Class,
                student.Section,
                student.RollNumber,
                student.SchoolStudentId,
                student.IsActive
            ))
            .ToArrayAsync(cancellationToken);
        return new PagedResult<StudentSummaryResponse>(items, page, pageSize, total);
    }

    public async Task<StudentResponse> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var student = await dbContext
            .Students.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw StudentExceptions.NotFound();
        var school = await schoolLookup.GetAsync(student.SchoolId, cancellationToken)
            ?? throw StudentExceptions.SchoolNotFound();
        return ToResponse(student, school);
    }

    public async Task<StudentSaveResponse> UpdateAsync(
        Guid id,
        UpdateStudentRequest request,
        CancellationToken cancellationToken
    )
    {
        var student = await dbContext.Students.FirstOrDefaultAsync(
            item => item.Id == id,
            cancellationToken
        ) ?? throw StudentExceptions.NotFound();
        if (!student.IsActive)
            throw StudentExceptions.Archived();
        UpdateStudent(student, request);
        await EnsureNoDuplicateAsync(student.SchoolId, student.DuplicateKey, id, cancellationToken);
        await SaveWithDuplicateHandlingAsync(cancellationToken);
        return await SaveResponseAsync(student, cancellationToken);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken)
    {
        var student = await dbContext.Students.FirstOrDefaultAsync(
            item => item.Id == id,
            cancellationToken
        ) ?? throw StudentExceptions.NotFound();
        if (!student.IsActive)
            throw StudentExceptions.Archived();
        student.Archive();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private Student CreateStudent(CreateStudentRequest request, Guid schoolId) =>
        new(
            Guid.CreateVersion7(),
            currentUser.OrganizationId,
            schoolId,
            request.FullName,
            request.Class,
            request.Section,
            request.RollNumber,
            StudentKeys.NormalizeId(request.SchoolStudentId),
            StudentKeys.Normalize(request.FullName),
            StudentKeys.BuildDuplicateKey(
                request.FullName,
                request.Class,
                request.Section,
                request.RollNumber
            ),
            DateTime.UtcNow
        );

    private static void UpdateStudent(Student student, UpdateStudentRequest request) =>
        student.Update(
            request.FullName,
            request.Class,
            request.Section,
            request.RollNumber,
            StudentKeys.NormalizeId(request.SchoolStudentId),
            StudentKeys.Normalize(request.FullName),
            StudentKeys.BuildDuplicateKey(
                request.FullName,
                request.Class,
                request.Section,
                request.RollNumber
            )
        );

    private async Task EnsureNoDuplicateAsync(
        Guid schoolId,
        string duplicateKey,
        Guid? excludedId,
        CancellationToken cancellationToken
    )
    {
        if (
            await dbContext.Students.AnyAsync(
                student =>
                    student.SchoolId == schoolId
                    && student.DuplicateKey == duplicateKey
                    && (excludedId == null || student.Id != excludedId.Value),
                cancellationToken
            )
        )
            throw StudentExceptions.Duplicate();
    }

    private async Task<StudentSaveResponse> SaveResponseAsync(
        Student student,
        CancellationToken cancellationToken
    )
    {
        var school = await schoolLookup.GetAsync(student.SchoolId, cancellationToken)
            ?? throw StudentExceptions.SchoolNotFound();
        var candidates = await dbContext
            .Students.AsNoTracking()
            .Where(other =>
                other.Id != student.Id
                && other.SchoolId == student.SchoolId
                && other.NormalizedName == student.NormalizedName
            )
            .ToArrayAsync(cancellationToken);
        var duplicates = candidates
            .Where(other =>
                StudentKeys.Normalize(other.Class) == StudentKeys.Normalize(student.Class)
                && StudentKeys.Normalize(other.Section) == StudentKeys.Normalize(student.Section)
                && StudentKeys.Normalize(other.RollNumber)
                    != StudentKeys.Normalize(student.RollNumber)
            )
            .Select(ToSummary)
            .ToArray();
        return new StudentSaveResponse(ToResponse(student, school), duplicates);
    }

    private async Task SaveWithDuplicateHandlingAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == StudentConstraintNames.SchoolDuplicateKeyUniqueIndex)
        {
            throw StudentExceptions.Duplicate();
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == StudentConstraintNames.SchoolStudentIdUniqueIndex)
        {
            throw StudentExceptions.SchoolStudentIdConflict();
        }
    }

    private static StudentSummaryResponse ToSummary(Student student) =>
        new(
            student.Id,
            student.FullName,
            student.Class,
            student.Section,
            student.RollNumber,
            student.SchoolStudentId,
            student.IsActive
        );

    private static StudentResponse ToResponse(Student student, SchoolReference school) =>
        new(
            student.Id,
            student.OrganizationId,
            student.SchoolId,
            school.Name,
            school.Code,
            student.FullName,
            student.Class,
            student.Section,
            student.RollNumber,
            student.SchoolStudentId,
            student.NormalizedName,
            student.DuplicateKey,
            student.IsActive,
            student.Version,
            student.CreatedAt,
            student.UpdatedAt
        );
}
