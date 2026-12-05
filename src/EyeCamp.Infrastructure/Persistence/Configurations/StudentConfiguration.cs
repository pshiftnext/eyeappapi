using EyeCamp.Application.Modules.Students;
using EyeCamp.Domain.Modules.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");
        builder.HasKey(student => student.Id);
        builder.Property(student => student.OrganizationId).IsRequired();
        builder.Property(student => student.SchoolId).IsRequired();
        builder
            .Property(student => student.FullName)
            .IsRequired()
            .HasMaxLength(Student.FullNameMaxLength);
        builder
            .Property(student => student.Class)
            .IsRequired()
            .HasMaxLength(Student.ClassMaxLength);
        builder.Property(student => student.Section).HasMaxLength(Student.SectionMaxLength);
        builder.Property(student => student.RollNumber).HasMaxLength(Student.RollNumberMaxLength);
        builder
            .Property(student => student.SchoolStudentId)
            .HasMaxLength(Student.SchoolStudentIdMaxLength);
        builder
            .Property(student => student.NormalizedName)
            .IsRequired()
            .HasMaxLength(Student.FullNameMaxLength);
        builder
            .Property(student => student.DuplicateKey)
            .IsRequired()
            .HasMaxLength(Student.DuplicateKeyMaxLength);
        builder.Property(student => student.Version).IsRequired();
        builder.Property(student => student.CreatedAt).IsRequired();
        builder
            .HasIndex(student => new { student.SchoolId, student.DuplicateKey })
            .IsUnique()
            .HasDatabaseName(StudentConstraintNames.SchoolDuplicateKeyUniqueIndex);
        builder
            .HasIndex(student => new { student.SchoolId, student.SchoolStudentId })
            .IsUnique()
            .HasFilter("[SchoolStudentId] IS NOT NULL")
            .HasDatabaseName(StudentConstraintNames.SchoolStudentIdUniqueIndex);
        builder.HasIndex(student => new
        {
            student.SchoolId,
            student.Class,
            student.Section,
        });
        builder.HasIndex(student => new { student.SchoolId, student.NormalizedName });
    }
}
