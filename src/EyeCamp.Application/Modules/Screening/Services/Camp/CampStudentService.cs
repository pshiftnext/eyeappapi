using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.DTOs;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Students.Contracts;
using EyeCamp.Application.Modules.Teams.Scope;

namespace EyeCamp.Application.Modules.Screening.Services.Camp;

public sealed class CampStudentService(
    ICampLookup camps,
    IStudentDirectory students,
    ITeamScope scope
)
{
    public async Task<IReadOnlyCollection<StudentIdentity>> SearchAsync(
        Guid campId,
        string? search,
        CancellationToken ct
    )
    {
        var camp = await GetActiveCampAsync(campId, ct);
        return await students.SearchAsync(camp.SchoolId, search, 20, ct);
    }

    public async Task<StudentRegistrationResult> RegisterAsync(
        Guid campId,
        RegisterStudentRequest request,
        CancellationToken ct
    )
    {
        var camp = await GetActiveCampAsync(campId, ct);
        var identity = new NewStudentIdentity(
            request.FullName,
            request.Class,
            request.Section,
            request.RollNumber,
            request.SchoolStudentId
        );
        return await students.CreateAsync(camp.SchoolId, identity, ct);
    }

    private async Task<AssignedCamp> GetActiveCampAsync(Guid campId, CancellationToken ct)
    {
        var camp = await camps.GetAssignedCampAsync(campId, scope.TeamIds, ct);
        return camp is { IsInProgress: true } ? camp : throw ScreeningExceptions.CampNotAvailable();
    }
}
