using Microsoft.AspNetCore.Authorization;

namespace EyeCamp.API.Security.Authorization;

internal sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;
