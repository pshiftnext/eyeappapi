namespace EyeCamp.Domain.Modules.Teams;

public sealed class TeamMembership
{
    private TeamMembership() { }

    public TeamMembership(Guid id, Guid teamId, Guid userId, DateTime joinedAt)
    {
        Id = id;
        TeamId = teamId;
        UserId = userId;
        JoinedAt = joinedAt;
    }

    public Guid Id { get; private set; }

    public Guid TeamId { get; private set; }

    public Guid UserId { get; private set; }

    public DateTime JoinedAt { get; private set; }

    public DateTime? LeftAt { get; private set; }

    public void Leave(DateTime leftAt)
    {
        if (LeftAt is not null)
            return;

        LeftAt = leftAt;
    }
}
