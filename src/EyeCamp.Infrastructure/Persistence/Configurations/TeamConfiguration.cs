using EyeCamp.Application.Modules.Teams;
using EyeCamp.Domain.Modules.Organizations;
using EyeCamp.Domain.Modules.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("Teams");
        builder.HasKey(team => team.Id);
        builder.Property(team => team.Name).IsRequired().HasMaxLength(Team.NameMaxLength);
        builder.Property(team => team.OrganizationId).IsRequired();
        builder.Property(team => team.CreatedAt).IsRequired();
        builder
            .HasIndex(team => team.Name)
            .IsUnique()
            .HasDatabaseName(TeamConstraintNames.NameUniqueIndex);
        builder
            .HasOne<Organization>()
            .WithMany()
            .HasForeignKey(team => team.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
