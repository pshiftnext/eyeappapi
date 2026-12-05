namespace EyeCamp.Application.Modules.Users;

public interface IUserLookup
{
    Task<IReadOnlyDictionary<Guid, UserSummary>> GetSummariesAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken
    );

    Task<IReadOnlyCollection<UserStaffingReference>> GetStaffingReferencesAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken
    );
}
