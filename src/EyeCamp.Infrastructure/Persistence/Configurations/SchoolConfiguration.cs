using EyeCamp.Application.Modules.Schools;
using EyeCamp.Domain.Modules.Organizations;
using EyeCamp.Domain.Modules.Schools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class SchoolConfiguration : IEntityTypeConfiguration<School>
{
    public void Configure(EntityTypeBuilder<School> builder)
    {
        builder.ToTable("Schools");
        builder.HasKey(school => school.Id);
        builder.Property(school => school.OrganizationId).IsRequired();
        builder.Property(school => school.Name).IsRequired().HasMaxLength(School.NameMaxLength);
        builder.Property(school => school.Code).IsRequired().HasMaxLength(School.CodeMaxLength);
        builder
            .Property(school => school.Address)
            .IsRequired()
            .HasMaxLength(School.AddressMaxLength);
        builder
            .Property(school => school.ContactPerson)
            .IsRequired()
            .HasMaxLength(School.ContactPersonMaxLength);
        builder
            .Property(school => school.ContactNumber)
            .IsRequired()
            .HasMaxLength(School.ContactNumberMaxLength);
        builder.Property(school => school.Email).HasMaxLength(School.EmailMaxLength);
        builder.Property(school => school.CreatedAt).IsRequired();
        builder
            .HasIndex(school => school.Code)
            .IsUnique()
            .HasDatabaseName(SchoolConstraintNames.CodeUniqueIndex);
        builder
            .HasOne<Organization>()
            .WithMany()
            .HasForeignKey(school => school.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
