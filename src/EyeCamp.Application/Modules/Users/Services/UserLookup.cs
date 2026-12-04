using EyeCamp.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Users.Services;

internal sealed class UserLookup(IEyeCampDbContext dbContext) : IUserLookup
{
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
