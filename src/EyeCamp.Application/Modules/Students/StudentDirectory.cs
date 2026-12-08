using EyeCamp.Application.Modules.Students.Contracts;
using EyeCamp.Application.Modules.Students.Services;
using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Students;

public sealed class StudentDirectory(IEyeCampDbContext dbContext, StudentService studentService)
    : IStudentDirectory
{
    public async Task<IReadOnlyCollection<StudentIdentity>> SearchAsync(
        Guid schoolId,
        string? search,
        int take,
        CancellationToken cancellationToken
    )
    {
        var students = dbContext
            .Students.AsNoTracking()
            .Where(student => student.SchoolId == schoolId && student.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            students = students.Where(student =>
                student.FullName.Contains(term)
                || (student.RollNumber != null && student.RollNumber.Contains(term))
                || (student.SchoolStudentId != null && student.SchoolStudentId.Contains(term))
            );
        }
        return await students
            .OrderBy(student => student.FullName)
            .Take(Math.Clamp(take, 1, 20))
            .Select(student => new StudentIdentity(
                student.Id,
                student.SchoolId,
                student.FullName,
                student.Class,
                student.Section,
                student.RollNumber,
                student.SchoolStudentId,
                student.IsActive
            ))
            .ToArrayAsync(cancellationToken);
    }

    public async Task<StudentIdentity?> GetAsync(
        Guid studentId,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .Students.AsNoTracking()
            .Where(student => student.Id == studentId)
            .Select(student => new StudentIdentity(
                student.Id,
                student.SchoolId,
                student.FullName,
                student.Class,
                student.Section,
                student.RollNumber,
                student.SchoolStudentId,
                student.IsActive
            ))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyCollection<StudentIdentity>> GetManyAsync(
        IReadOnlyCollection<Guid> studentIds,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .Students.AsNoTracking()
            .Where(student => studentIds.Contains(student.Id))
            .Select(student => new StudentIdentity(
                student.Id,
                student.SchoolId,
                student.FullName,
                student.Class,
                student.Section,
                student.RollNumber,
                student.SchoolStudentId,
                student.IsActive
            ))
            .ToArrayAsync(cancellationToken);

    public async Task<StudentRegistrationResult> CreateAsync(
        Guid schoolId,
        NewStudentIdentity identity,
        CancellationToken cancellationToken
    )
    {
        var saved = await studentService.CreateAsync(
            new CreateStudentRequest(
                schoolId,
                identity.FullName,
                identity.Class,
                identity.Section,
                identity.RollNumber,
                identity.SchoolStudentId
            ),
            cancellationToken
        );
        var student = saved.Student;
        var result = ToIdentity(
            student.Id,
            schoolId,
            student.FullName,
            student.Class,
            student.Section,
            student.RollNumber,
            student.SchoolStudentId,
            student.IsActive
        );
        var duplicates = saved
            .PossibleDuplicates.Select(item =>
                ToIdentity(
                    item.Id,
                    schoolId,
                    item.FullName,
                    item.Class,
                    item.Section,
                    item.RollNumber,
                    item.SchoolStudentId,
                    item.IsActive
                )
            )
            .ToArray();
        return new StudentRegistrationResult(result, duplicates);
    }

    private static StudentIdentity ToIdentity(
        Guid id,
        Guid schoolId,
        string name,
        string @class,
        string? section,
        string? roll,
        string? studentId,
        bool active
    ) => new(id, schoolId, name, @class, section, roll, studentId, active);
}
