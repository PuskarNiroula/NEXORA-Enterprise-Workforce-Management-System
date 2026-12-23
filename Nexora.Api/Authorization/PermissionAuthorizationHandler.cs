using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;
using NEXORA.Application.Interfaces.Authorization;

namespace Nexora.Api.Authorization;

public class PermissionAuthorizationHandler(IPermissionService permissionService)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userIdValue = context.User.FindFirstValue(
            JwtRegisteredClaimNames.Sub
        );

        if (!Guid.TryParse(userIdValue, out var userId))
            return;

        var hasPermission = await permissionService.UserHasPermissionAsync(
            userId,
            requirement.PermissionName
        );

        if (hasPermission)
        {
            context.Succeed(requirement);
        }
    }
}