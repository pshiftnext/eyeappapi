using EyeCamp.Application.Modules.Camps;
using EyeCamp.Domain.Modules.Camps;
using EyeCamp.Domain.Modules.Organizations;
using EyeCamp.Domain.Modules.Schools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class CampConfiguration : IEntityTypeConfiguration<Camp>
{
    public void Configure(EntityTypeBuilder<Camp> builder)
    {
        builder.ToTable("Camps");
        builder.HasKey(camp => camp.Id);
        builder.Property(camp => camp.OrganizationId).IsRequired();
        builder.Property(camp => camp.SchoolId).IsRequired();
        builder.Property(camp => camp.Name).IsRequired().HasMaxLength(Camp.NameMaxLength);
        builder.Property(camp => camp.StartAt).IsRequired();
        builder.Property(camp => camp.EndAt).IsRequired();
        builder
            .Property(camp => camp.Status)
            .HasConversion(
                status => CampStatusCodes.Get(status),
                code => CampStatusCodes.ParsePersisted(code)
            )
            .HasMaxLength(30)
            .IsRequired();
        builder.Property(camp => camp.Notes).HasMaxLength(Camp.NotesMaxLength);
        builder.Property(camp => camp.StartedAt);
        builder.Property(camp => camp.CreatedAt).IsRequired();
        builder.HasIndex(camp => camp.SchoolId);
        builder.HasIndex(camp => camp.Status);
        builder.HasIndex(camp => camp.StartAt);
        builder
            .HasOne<Organization>()
            .WithMany()
            .HasForeignKey(camp => camp.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder
            .HasOne<School>()
            .WithMany()
            .HasForeignKey(camp => camp.SchoolId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
