using EyeCamp.Application.Modules.Students.Import;
using EyeCamp.Domain.Modules.Students;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class StudentImportConfiguration : IEntityTypeConfiguration<StudentImport>
{
    public void Configure(EntityTypeBuilder<StudentImport> builder)
    {
        builder.ToTable("StudentImports");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.FileName).IsRequired().HasMaxLength(260);
        builder
            .Property(item => item.Status)
            .HasConversion(
                status =>
                    status == StudentImportStatus.Previewed ? "previewed"
                    : status == StudentImportStatus.Confirmed ? "confirmed"
                    : "discarded",
                code =>
                    code == "previewed" ? StudentImportStatus.Previewed
                    : code == "confirmed" ? StudentImportStatus.Confirmed
                    : StudentImportStatus.Discarded
            )
            .HasMaxLength(20);
        builder.HasIndex(item => new { item.SchoolId, item.CreatedAt });
    }
}
