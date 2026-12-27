using Microsoft.AspNetCore.Authorization;

namespace NEXORA;

public class HasPermissionAttribute:AuthorizeAttribute
{
    public HasPermissionAttribute(string permissionName)
    {
        Policy = permissionName;
    }
    
}