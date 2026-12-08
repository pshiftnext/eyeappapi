using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Domain.Modules.Screening;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class VisitEventConfiguration : IEntityTypeConfiguration<VisitEvent>
{
    public void Configure(EntityTypeBuilder<VisitEvent> builder)
    {
        builder.ToTable("VisitEvents");
        builder.HasKey(item => item.Id);
        builder
            .Property(item => item.Type)
            .HasConversion(
                value =>
                    value == VisitEventType.VisitCreated
                        ? VisitEventTypeCodes.VisitCreated
                        : VisitEventTypeCodes.StageSubmitted,
                value =>
                    value == VisitEventTypeCodes.VisitCreated
                        ? VisitEventType.VisitCreated
                        : VisitEventType.StageSubmitted
            )
            .HasMaxLength(40);
        builder.HasIndex(item => new { item.VisitId, item.OccurredAt });
        builder
            .HasOne<Visit>()
            .WithMany()
            .HasForeignKey(item => item.VisitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
