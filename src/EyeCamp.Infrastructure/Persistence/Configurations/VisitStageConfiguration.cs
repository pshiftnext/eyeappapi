using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Domain.Modules.Screening;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyeCamp.Infrastructure.Persistence.Configurations;

internal sealed class VisitStageConfiguration : IEntityTypeConfiguration<VisitStage>
{
    public void Configure(EntityTypeBuilder<VisitStage> builder)
    {
        builder.ToTable("VisitStages");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Data).HasColumnType("nvarchar(max)");
        builder
            .Property(item => item.Status)
            .HasConversion(
                value =>
                    value == ScreeningStageStatus.Draft
                        ? StageStatusCodes.Draft
                        : StageStatusCodes.Submitted,
                value =>
                    value == StageStatusCodes.Draft
                        ? ScreeningStageStatus.Draft
                        : ScreeningStageStatus.Submitted
            )
            .HasMaxLength(30);
        builder.Property(item => item.Version).IsConcurrencyToken();
        builder.HasIndex(item => new { item.VisitId, item.Stage }).IsUnique();
        builder
            .HasOne<Visit>()
            .WithMany()
            .HasForeignKey(item => item.VisitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
