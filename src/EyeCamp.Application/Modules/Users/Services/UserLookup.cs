using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Users.Services;

internal sealed class UserLookup(IEyeCampDbContext dbContext) : IUserLookup
{
    public async Task<IReadOnlyCollection<UserStaffingReference>> GetStaffingReferencesAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken
    )
    {
        var roles = await dbContext
            .Users.AsNoTracking()
            .Where(user => userIds.Contains(user.Id))
            .SelectMany(user =>
                user.Roles.Select(role => new
                {
                    user.Id,
                    user.IsActive,
                    role.Role,
                })
            )
            .ToArrayAsync(cancellationToken);
        return roles
            .GroupBy(item => new { item.Id, item.IsActive })
            .Select(group => new UserStaffingReference(
                group.Key.Id,
                group.Key.IsActive,
                group.Select(item => item.Role).ToArray()
            ))
            .ToArray();
    }

    public async Task<IReadOnlyDictionary<Guid, UserSummary>> GetSummariesAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .Users.AsNoTracking()
            .Where(user => userIds.Contains(user.Id))
            .Select(user => new UserSummary(user.Id, user.FirstName, user.LastName, user.IsActive))
            .ToDictionaryAsync(user => user.Id, cancellationToken);
}
