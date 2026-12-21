using Microsoft.AspNetCore.Mvc;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace Nexora.Api.Controllers;
[ApiController]
[Route("api/roles")]
public class RoleController(IRoleService service):ControllerBase
{

    [HttpGet("")]
    public async Task<IActionResult> Get()
    {
        try
        {
            var roles = await service.GetAllRoles();
            return Ok(roles);
        }
        catch (Exception ex)
        { 
            return BadRequest(ex.Message);
        }
    }
    
}