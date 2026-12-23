using Microsoft.AspNetCore.Authorization;

namespace Nexora.Api.Authorization;

public class PermissionAuthorizationHandler:AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
            PermissionRequirement requirement
        ){
        return Task.CompletedTask;
    }
}