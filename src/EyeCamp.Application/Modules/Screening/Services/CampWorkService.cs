using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.DTOs;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Students.Contracts;
using EyeCamp.Application.Modules.Teams.Scope;

namespace EyeCamp.Application.Modules.Screening.Services;

public sealed class CampWorkService(ICampLookup camps, IStudentDirectory students, ITeamScope scope)
{
    public async Task<IReadOnlyCollection<CampWorkResponse>> ListCampsAsync(CancellationToken ct) =>
        (await camps.ListInProgressWorkContextsAsync(scope.TeamIds, ct))
            .Select(item => new CampWorkResponse(item.CampId, item.CampName, item.TokenLabel))
            .ToArray();

    public async Task<IReadOnlyCollection<StudentIdentity>> SearchStudentsAsync(
        Guid campId,
        string? search,
        CancellationToken ct
    )
    {
        var context = await GetActiveCampAsync(campId, ct);
        return await students.SearchAsync(context.SchoolId, search, 20, ct);
    }

    public async Task<StudentRegistrationResult> RegisterStudentAsync(
        Guid campId,
        RegisterStudentRequest request,
        CancellationToken ct
    )
    {
        var context = await GetActiveCampAsync(campId, ct);
        var identity = new NewStudentIdentity(
            request.FullName,
            request.Class,
            request.Section,
            request.RollNumber,
            request.SchoolStudentId
        );
        return await students.CreateAsync(context.SchoolId, identity, ct);
    }

    private async Task<CampWorkContext> GetActiveCampAsync(Guid campId, CancellationToken ct)
    {
        var context = await camps.GetWorkContextAsync(campId, scope.TeamIds, ct);
        return context is { IsInProgress: true }
            ? context
            : throw ScreeningExceptions.CampNotAvailable();
    }
}
