namespace EyeCamp.Domain.Modules.Camps;

public sealed class CampTeam
{
    private CampTeam() { }

    public CampTeam(Guid id, Guid campId, Guid teamId, DateTime assignedAt)
    {
        Id = id;
        CampId = campId;
        TeamId = teamId;
        AssignedAt = assignedAt;
    }

    public Guid Id { get; private set; }
    public Guid CampId { get; private set; }
    public Guid TeamId { get; private set; }
    public DateTime AssignedAt { get; private set; }
    public DateTime? UnassignedAt { get; private set; }

    public void Unassign(DateTime now) => UnassignedAt ??= now;
}
