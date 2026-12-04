using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Schools.Services;

internal sealed class SchoolLookup(IEyeCampDbContext dbContext) : ISchoolLookup
{
    public async Task<SchoolReference?> GetAsync(
        Guid schoolId,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .Schools.AsNoTracking()
            .Where(school => school.Id == schoolId)
            .Select(school => new SchoolReference(
                school.Id,
                school.Name,
                school.Code,
                school.IsActive
            ))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, SchoolReference>> GetManyAsync(
        IReadOnlyCollection<Guid> schoolIds,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .Schools.AsNoTracking()
            .Where(school => schoolIds.Contains(school.Id))
            .Select(school => new SchoolReference(
                school.Id,
                school.Name,
                school.Code,
                school.IsActive
            ))
            .ToDictionaryAsync(school => school.Id, cancellationToken);
}
