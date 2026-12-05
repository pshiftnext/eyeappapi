

namespace EyeCamp.Application.Modules.Camps.DTOs;
    internal sealed record CampWindow(DateTime StartAt, DateTime EndAt); 
internal sealed record TeamAvailabilityRequest(Guid TeamId, CampWindow Window, Guid? IgnoreCampId);

internal sealed record UserAvailabilityRequest(
    IReadOnlyCollection<Guid> UserIds,
    CampWindow Window,
    Guid IgnoreTeamId
);