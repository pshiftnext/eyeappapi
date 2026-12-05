using EyeCamp.Domain.Camps;
using EyeCamp.Domain.Modules.Organizations;
using EyeCamp.Domain.Modules.Schools;
using EyeCamp.Domain.Modules.Teams;
using EyeCamp.Domain.Modules.Users;
using EyeCamp.Domain.Students;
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

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
