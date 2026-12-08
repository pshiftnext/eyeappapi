using EyeCamp.Domain.Common;

namespace EyeCamp.Domain.Modules.Screening;

public sealed class VisitStage : IHasUpdatedAt
{
    private VisitStage() { }

    public VisitStage(Guid id, Guid visitId, Guid campId, Guid teamId, int stage, DateTime now)
    {
        Id = id;
        VisitId = visitId;
        CampId = campId;
        TeamId = teamId;
        Stage = stage;
        CreatedAt = now;
        UpdatedAt = now;
        Version = 1;
    }

    public Guid Id { get; private set; }
    public Guid VisitId { get; private set; }
    public Guid CampId { get; private set; }
    public Guid TeamId { get; private set; }
    public int Stage { get; private set; }
    public ScreeningStageStatus Status { get; private set; } = ScreeningStageStatus.Draft;
    public string? Data { get; private set; }
    public int SchemaVersion { get; private set; } = 1;
    public Guid? LastSavedByUserId { get; private set; }
    public DateTime? LastSavedAt { get; private set; }
    public Guid? SubmittedByUserId { get; private set; }
    public DateTime? SubmittedAt { get; private set; }
    public long Version { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    DateTime? IHasUpdatedAt.UpdatedAt
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }

    public void Save(string data, Guid userId, DateTime now)
    {
        Data = data;
        LastSavedByUserId = userId;
        LastSavedAt = now;
        Version++;
    }

    public void Submit(Guid userId, DateTime now)
    {
        Status = ScreeningStageStatus.Submitted;
        SubmittedByUserId = userId;
        SubmittedAt = now;
        Version++;
    }
}
