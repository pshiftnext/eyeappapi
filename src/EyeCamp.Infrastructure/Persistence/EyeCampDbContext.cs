using System.Text.RegularExpressions;
using EyeCamp.Application.Common;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Common;
using EyeCamp.Domain.Modules.Camps;
using EyeCamp.Domain.Modules.Organizations;
using EyeCamp.Domain.Modules.Schools;
using EyeCamp.Domain.Modules.Screening;
using EyeCamp.Domain.Modules.Students;
using EyeCamp.Domain.Modules.Teams;
using EyeCamp.Domain.Modules.Users;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Infrastructure.Persistence;

public sealed class EyeCampDbContext(
    DbContextOptions<EyeCampDbContext> options,
    ITeamScope teamScope
) : DbContext(options), IEyeCampDbContext
{
    private bool CanAccessAllTeams => teamScope.CanAccessAllTeams;

    private IReadOnlyCollection<Guid> CurrentTeamIds => teamScope.TeamIds;

    public DbSet<Organization> Organizations => Set<Organization>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Team> Teams => Set<Team>();

    public DbSet<TeamMembership> TeamMemberships => Set<TeamMembership>();

    public DbSet<School> Schools => Set<School>();

    public DbSet<Camp> Camps => Set<Camp>();

    public DbSet<CampTeam> CampTeams => Set<CampTeam>();

    public DbSet<Student> Students => Set<Student>();

    public DbSet<StudentImport> StudentImports => Set<StudentImport>();

    public DbSet<StudentImportRow> StudentImportRows => Set<StudentImportRow>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<VisitStage> VisitStages => Set<VisitStage>();
    public DbSet<VisitEvent> VisitEvents => Set<VisitEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ApplyTeamScopeFilters(modelBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        SetUpdatedAtValues();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default
    )
    {
        SetUpdatedAtValues();
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (DbUpdateException exception)
            when (TryGetUniqueConstraintViolation(exception, out var constraintName))
        {
            throw new UniqueConstraintViolationException(constraintName!, exception);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw PersistenceExceptions.VersionConflict();
        }
    }

    private static bool TryGetUniqueConstraintViolation(
        DbUpdateException exception,
        out string? constraintName
    )
    {
        var sqlException = exception.InnerException as SqlException;
        if (sqlException?.Number is not (2601 or 2627))
        {
            constraintName = null;
            return false;
        }

        var match = Regex.Match(
            sqlException.Message,
            "(?:unique index|constraint) '([^']+)'",
            RegexOptions.IgnoreCase
        );
        constraintName = match.Success ? match.Groups[1].Value : string.Empty;
        return true;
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

    private void ApplyTeamScopeFilters(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<Team>()
            .HasQueryFilter("TeamScope", team =>
                CanAccessAllTeams || CurrentTeamIds.Contains(team.Id)
            );
        modelBuilder
            .Entity<TeamMembership>()
            .HasQueryFilter("TeamScope", membership =>
                CanAccessAllTeams || CurrentTeamIds.Contains(membership.TeamId)
            );
        // Screening records never grant unrestricted access, even to all-team users.
        modelBuilder
            .Entity<Visit>()
            .HasQueryFilter("TeamScope", visit => CurrentTeamIds.Contains(visit.TeamId));
        modelBuilder
            .Entity<VisitStage>()
            .HasQueryFilter("TeamScope", stage => CurrentTeamIds.Contains(stage.TeamId));
        modelBuilder
            .Entity<VisitEvent>()
            .HasQueryFilter("TeamScope", item => CurrentTeamIds.Contains(item.TeamId));
    }
}
