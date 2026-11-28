using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Common;
using EyeCamp.Domain.Modules.Organizations;
using EyeCamp.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Infrastructure.Persistence;

public sealed class EyeCampDbContext(DbContextOptions<EyeCampDbContext> options)
    : DbContext(options),
        IEyeCampDbContext
{
    public DbSet<Organization> Organizations => Set<Organization>();

    public DbSet<User> Users => Set<User>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        SetUpdatedAtValues();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default
    )
    {
        SetUpdatedAtValues();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void SetUpdatedAtValues()
    {
        var updatedAt = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<IHasUpdatedAt>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = updatedAt;
            }
        }
    }
}
