using Microsoft.AspNetCore.Authorization;

namespace Nexora.Api.Authorization;

public class PermissionRequirement(string permissionName):IAuthorizationRequirement
{
    public string PermissionName { get; private set; } = permissionName;
}