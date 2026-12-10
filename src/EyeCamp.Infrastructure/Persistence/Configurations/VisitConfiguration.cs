using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Domain.Modules.Screening;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class VisitConfiguration : IEntityTypeConfiguration<Visit>
{
    public void Configure(EntityTypeBuilder<Visit> builder)
    {
        builder.ToTable("Visits");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.TokenLabel).HasMaxLength(5).IsRequired();
        builder.Property(item => item.ClassAtVisit).HasMaxLength(50).IsRequired();
        builder.Property(item => item.SectionAtVisit).HasMaxLength(50);
        builder.Property(item => item.ReferralUrgency).HasMaxLength(30);
        builder.Property(item => item.CompletedAt);
        builder.Property(item => item.ReferralRequired);
        builder.Property(item => item.PrescriptionIssued);
        builder.Property(item => item.Version).IsConcurrencyToken();
        builder
            .Property(item => item.Status)
            .HasConversion(
                value =>
                    value == VisitStatus.InProgress
                        ? VisitStatusCodes.InProgress
                        : VisitStatusCodes.Completed,
                value =>
                    value == VisitStatusCodes.InProgress
                        ? VisitStatus.InProgress
                        : VisitStatus.Completed
            )
            .HasMaxLength(30);
        builder
            .HasIndex(item => new
            {
                item.CampId,
                item.TeamId,
                item.TokenNumber,
            })
            .IsUnique()
            .HasDatabaseName("UX_Visits_Camp_Team_TokenNumber");
        builder.HasIndex(item => new
        {
            item.CampId,
            item.TeamId,
            item.Status,
            item.CurrentStage,
        });
        builder.HasIndex(item => item.StudentId);
    }
}
