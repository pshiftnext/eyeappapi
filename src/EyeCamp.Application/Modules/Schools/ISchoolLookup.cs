namespace EyeCamp.Application.Modules.Schools;

public interface ISchoolLookup
{
    Task<SchoolReference?> GetAsync(Guid schoolId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, SchoolReference>> GetManyAsync(
        IReadOnlyCollection<Guid> schoolIds,
        CancellationToken cancellationToken
    );
}
