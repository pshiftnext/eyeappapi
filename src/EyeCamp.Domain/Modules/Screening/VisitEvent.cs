namespace EyeCamp.Domain.Modules.Screening;

public enum VisitEventType
{
    VisitCreated,
    StageSubmitted,
    VisitCompleted,
}

public sealed class VisitEvent
{
    private VisitEvent() { }

    public VisitEvent(
        Guid id,
        Guid visitId,
        Guid campId,
        Guid teamId,
        VisitEventType type,
        int? stage,
        Guid actorUserId,
        DateTime occurredAt
    )
    {
        Id = id;
        VisitId = visitId;
        CampId = campId;
        TeamId = teamId;
        Type = type;
        Stage = stage;
        ActorUserId = actorUserId;
        OccurredAt = occurredAt;
    }

    public Guid Id { get; private set; }
    public Guid VisitId { get; private set; }
    public Guid CampId { get; private set; }
    public Guid TeamId { get; private set; }
    public VisitEventType Type { get; private set; }
    public int? Stage { get; private set; }
    public Guid ActorUserId { get; private set; }
    public DateTime OccurredAt { get; private set; }
}
