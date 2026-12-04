namespace EyeCamp.Application.Modules.Teams.Scope;

public sealed class TeamScope : ITeamScope
{
    public bool CanAccessAllTeams { get; private set; }

    public IReadOnlyCollection<Guid> TeamIds { get; private set; } = Array.Empty<Guid>();

    public void Initialize(bool canAccessAllTeams, IReadOnlyCollection<Guid> teamIds)
    {
        CanAccessAllTeams = canAccessAllTeams;
        TeamIds = teamIds;
    }
}
