using EyeCamp.Application.Modules.Teams;
using EyeCamp.Domain.Modules.Teams;
using EyeCamp.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class TeamMembershipConfiguration : IEntityTypeConfiguration<TeamMembership>
{
    public void Configure(EntityTypeBuilder<TeamMembership> builder)
    {
        builder.ToTable("TeamMemberships");
        builder.HasKey(membership => membership.Id);
        builder.Property(membership => membership.TeamId).IsRequired();
        builder.Property(membership => membership.UserId).IsRequired();
        builder.Property(membership => membership.JoinedAt).IsRequired();
        builder.Property(membership => membership.LeftAt);
        builder
            .HasOne<Team>()
            .WithMany()
            .HasForeignKey(membership => membership.TeamId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(membership => membership.UserId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder
            .HasIndex(membership => new { membership.TeamId, membership.UserId })
            .IsUnique()
            .HasFilter("[LeftAt] IS NULL")
            .HasDatabaseName(TeamConstraintNames.CurrentMembershipUniqueIndex);
        builder.HasIndex(membership => membership.UserId);
    }
}
