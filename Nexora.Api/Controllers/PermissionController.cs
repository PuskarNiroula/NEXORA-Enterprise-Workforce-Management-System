using Microsoft.AspNetCore.Mvc;
using NEXORA.Domain.Constants.Permissions;

namespace Nexora.Api.Controllers;
[ApiController]
[Route("api/permissions")]
public class PermissionController:ControllerBase
{

    public IActionResult Index()
    {
        var permissions = PermissionRegistry.GetAll();
        return Ok(permissions);

    }
    
}