using EyeCamp.Application.Modules.Students.Contracts;

namespace EyeCamp.Application.Modules.Students;

public interface IStudentDirectory
{
    Task<IReadOnlyCollection<StudentIdentity>> SearchAsync(
        Guid schoolId,
        string? search,
        int take,
        CancellationToken cancellationToken
    );
    Task<StudentIdentity?> GetAsync(Guid studentId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<StudentIdentity>> GetManyAsync(
        IReadOnlyCollection<Guid> studentIds,
        CancellationToken cancellationToken
    );
    Task<StudentRegistrationResult> CreateAsync(
        Guid schoolId,
        NewStudentIdentity identity,
        CancellationToken cancellationToken
    );
}
