using EyeCamp.Application.Modules.Students.Import;
using EyeCamp.Domain.Modules.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class StudentImportRowConfiguration : IEntityTypeConfiguration<StudentImportRow>
{
    public void Configure(EntityTypeBuilder<StudentImportRow> builder)
    {
        builder.ToTable("StudentImportRows");
        builder.HasKey(row => row.Id);
        builder.Property(row => row.SchoolStudentId).HasMaxLength(Student.SchoolStudentIdMaxLength);
        builder.Property(row => row.FullName).HasMaxLength(Student.FullNameMaxLength);
        builder.Property(row => row.Class).HasMaxLength(Student.ClassMaxLength);
        builder.Property(row => row.Section).HasMaxLength(Student.SectionMaxLength);
        builder.Property(row => row.RollNumber).HasMaxLength(Student.RollNumberMaxLength);
        builder.Property(row => row.ReasonCode).HasMaxLength(50);
        builder
            .Property(row => row.Outcome)
            .HasConversion(
                outcome =>
                    outcome == StudentImportOutcome.New ? "new"
                    : outcome == StudentImportOutcome.Update ? "update"
                    : outcome == StudentImportOutcome.Unchanged ? "unchanged"
                    : outcome == StudentImportOutcome.PossibleDuplicate ? "possible_duplicate"
                    : outcome == StudentImportOutcome.DuplicateInFile ? "duplicate_in_file"
                    : "rejected",
                code =>
                    code == "new" ? StudentImportOutcome.New
                    : code == "update" ? StudentImportOutcome.Update
                    : code == "unchanged" ? StudentImportOutcome.Unchanged
                    : code == "possible_duplicate" ? StudentImportOutcome.PossibleDuplicate
                    : code == "duplicate_in_file" ? StudentImportOutcome.DuplicateInFile
                    : StudentImportOutcome.Rejected
            )
            .HasMaxLength(30);
        builder.HasIndex(row => new { row.ImportId, row.RowNumber }).IsUnique();
        builder
            .HasOne<StudentImport>()
            .WithMany()
            .HasForeignKey(row => row.ImportId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
