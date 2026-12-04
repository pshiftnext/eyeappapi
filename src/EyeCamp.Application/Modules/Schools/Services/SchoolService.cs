using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Schools.DTOs;
using EyeCamp.Application.Modules.Schools.Exceptions;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Schools;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Schools.Services;

public sealed class SchoolService(IEyeCampDbContext dbContext, ICurrentUser currentUser)
{
    public async Task<SchoolResponse> CreateAsync(
        CreateSchoolRequest request,
        CancellationToken cancellationToken
    )
    {
        var school = new School(
            Guid.NewGuid(),
            currentUser.OrganizationId,
            request.Name,
            request.Code,
            request.Address,
            request.ContactPerson,
            request.ContactNumber,
            request.Email,
            DateTime.UtcNow
        );
        await EnsureCodeAvailableAsync(school.Code, null, cancellationToken);
        dbContext.Schools.Add(school);
        await SaveWithCodeConflictHandlingAsync(cancellationToken);
        return ToResponse(school);
    }

    public async Task<PagedResult<SchoolSummaryResponse>> ListAsync(
        int page,
        int pageSize,
        bool? isActive,
        string? search,
        CancellationToken cancellationToken
    )
    {
        var schools = dbContext.Schools.AsNoTracking();
        if (isActive.HasValue)
            schools = schools.Where(school => school.IsActive == isActive.Value);
        schools = ApplySearch(schools, search);
        var totalCount = await schools.CountAsync(cancellationToken);
        var items = await schools
            .OrderBy(school => school.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(school => new SchoolSummaryResponse(
                school.Id,
                school.Name,
                school.Code,
                school.IsActive
            ))
            .ToArrayAsync(cancellationToken);
        return new PagedResult<SchoolSummaryResponse>(items, page, pageSize, totalCount);
    }

    public async Task<SchoolResponse> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var school = await dbContext
            .Schools.AsNoTracking()
            .FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken)
            ?? throw SchoolExceptions.NotFound();
        return ToResponse(school);
    }

    public async Task<SchoolResponse> UpdateAsync(
        Guid id,
        UpdateSchoolRequest request,
        CancellationToken cancellationToken
    )
    {
        var school = await dbContext.Schools.FirstOrDefaultAsync(
            existing => existing.Id == id,
            cancellationToken
        ) ?? throw SchoolExceptions.NotFound();
        if (!school.IsActive)
            throw SchoolExceptions.Archived();
        school.Update(
            request.Name,
            request.Code,
            request.Address,
            request.ContactPerson,
            request.ContactNumber,
            request.Email
        );
        await EnsureCodeAvailableAsync(school.Code, id, cancellationToken);
        await SaveWithCodeConflictHandlingAsync(cancellationToken);
        return ToResponse(school);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken)
    {
        var school = await dbContext.Schools.FirstOrDefaultAsync(
            existing => existing.Id == id,
            cancellationToken
        ) ?? throw SchoolExceptions.NotFound();
        if (!school.IsActive)
            throw SchoolExceptions.Archived();
        school.Archive();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<School> ApplySearch(IQueryable<School> schools, string? search)
    {
        var term = search?.Trim();
        return string.IsNullOrEmpty(term)
            ? schools
            : schools.Where(school => school.Name.Contains(term) || school.Code.Contains(term));
    }

    private async Task EnsureCodeAvailableAsync(
        string code,
        Guid? excludedId,
        CancellationToken cancellationToken
    )
    {
        var conflict = await dbContext.Schools.AnyAsync(
            school => school.Code == code && (excludedId == null || school.Id != excludedId),
            cancellationToken
        );
        if (conflict)
            throw SchoolExceptions.CodeConflict();
    }

    private async Task SaveWithCodeConflictHandlingAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == SchoolConstraintNames.CodeUniqueIndex)
        {
            throw SchoolExceptions.CodeConflict();
        }
    }

    private static SchoolResponse ToResponse(School school) =>
        new(
            school.Id,
            school.OrganizationId,
            school.Name,
            school.Code,
            school.Address,
            school.ContactPerson,
            school.ContactNumber,
            school.Email,
            school.IsActive,
            school.CreatedAt,
            school.UpdatedAt
        );
}
