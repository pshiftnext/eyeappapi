using EyeCamp.Domain.Modules.Camps;
using EyeCamp.Domain.Modules.Organizations;
using EyeCamp.Domain.Modules.Schools;
using EyeCamp.Domain.Modules.Screening;
using EyeCamp.Domain.Modules.Students;
using EyeCamp.Domain.Modules.Teams;
using EyeCamp.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Persistence;

public interface IEyeCampDbContext
{
    DbSet<Organization> Organizations { get; }

    DbSet<User> Users { get; }

    DbSet<Team> Teams { get; }

    DbSet<TeamMembership> TeamMemberships { get; }

    DbSet<School> Schools { get; }

    DbSet<Camp> Camps { get; }

    DbSet<CampTeam> CampTeams { get; }

    DbSet<Student> Students { get; }

    DbSet<StudentImport> StudentImports { get; }

    DbSet<StudentImportRow> StudentImportRows { get; }

    DbSet<Visit> Visits { get; }
    DbSet<VisitStage> VisitStages { get; }
    DbSet<VisitEvent> VisitEvents { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
