using EyeCamp.Domain.Modules.Organizations;
using EyeCamp.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Persistence;

public interface IEyeCampDbContext
{
    DbSet<Organization> Organizations { get; }

    DbSet<User> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
