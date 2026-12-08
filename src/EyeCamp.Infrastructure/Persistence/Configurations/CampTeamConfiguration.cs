using EyeCamp.Application.Modules.Camps;
using EyeCamp.Domain.Modules.Camps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class CampTeamConfiguration : IEntityTypeConfiguration<CampTeam>
{
    public void Configure(EntityTypeBuilder<CampTeam> builder)
    {
        builder.ToTable("CampTeams");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.CampId).IsRequired();
        builder.Property(item => item.TeamId).IsRequired();
        builder.Property(item => item.TokenLabel).HasMaxLength(5).IsRequired();
        builder.Property(item => item.AssignedAt).IsRequired();
        builder.Property(item => item.UnassignedAt);
        builder
            .HasOne<Camp>()
            .WithMany()
            .HasForeignKey(item => item.CampId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder
            .HasIndex(item => new { item.CampId, item.TeamId })
            .IsUnique()
            .HasFilter("[UnassignedAt] IS NULL")
            .HasDatabaseName(CampTeamConstraintNames.ActiveAssignmentUniqueIndex);
        builder.HasIndex(item => item.TeamId);
        builder
            .HasIndex(item => new { item.CampId, item.TokenLabel })
            .IsUnique()
            .HasFilter("[UnassignedAt] IS NULL")
            .HasDatabaseName(CampTeamConstraintNames.ActiveTokenLabelUniqueIndex);
    }
}
