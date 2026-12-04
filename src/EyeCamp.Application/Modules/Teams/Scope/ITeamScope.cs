namespace EyeCamp.Application.Modules.Teams.Scope;

public interface ITeamScope
{
    bool CanAccessAllTeams { get; }

    IReadOnlyCollection<Guid> TeamIds { get; }
}
