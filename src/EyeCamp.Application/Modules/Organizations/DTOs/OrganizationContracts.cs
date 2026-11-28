namespace EyeCamp.Application.Modules.Organizations.DTOs;

public sealed record CreateOrganizationRequest(string Name);

public sealed record UpdateOrganizationRequest(string Name);

public sealed record OrganizationResponse(Guid Id, string Name);
