using Microsoft.AspNetCore.Authorization;

namespace EyeCamp.API.Security;

internal sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;
