using Microsoft.AspNetCore.Authorization;

namespace EyeCamp.API.Security;

public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission)
    {
        Policy = permission;
    }
}
