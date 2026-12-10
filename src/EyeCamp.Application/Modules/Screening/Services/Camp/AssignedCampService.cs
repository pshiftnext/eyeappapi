using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.DTOs;
using EyeCamp.Application.Modules.Teams.Scope;

namespace EyeCamp.Application.Modules.Screening.Services.Camp;

public sealed class AssignedCampService(ICampLookup camps, ITeamScope scope)
{
    public async Task<IReadOnlyCollection<AssignedCampResponse>> ListAsync(CancellationToken ct) =>
        (await camps.ListInProgressAssignedCampsAsync(scope.TeamIds, ct))
            .Select(camp => new AssignedCampResponse(camp.CampId, camp.CampName, camp.TokenLabel))
            .ToArray();
}
