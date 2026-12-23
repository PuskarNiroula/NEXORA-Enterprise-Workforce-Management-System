using Microsoft.AspNetCore.Authorization;

namespace Nexora.Api.Authorization;

public class HasPermissionAttribute:AuthorizeAttribute
{
    public HasPermissionAttribute(string permissionName)
    {
        Policy = permissionName;
    }
    
}