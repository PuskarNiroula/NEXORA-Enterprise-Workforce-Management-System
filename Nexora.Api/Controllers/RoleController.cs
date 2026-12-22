using Microsoft.AspNetCore.Mvc;
using Nexora.Api.RequestModel;
using NEXORA.Application.Dto.Role;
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

    [HttpPost("create")]
    public async Task<IActionResult> Create(RoleCreateRequestModel model)
    {
        try
        {
            var roleCreateDto = new RoleCreateDto(model.Name, model.Description);
            await service.CreateRole(roleCreateDto);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        try
        {
            var role = await service.GetRoleById(id);
            return Ok(role);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] RoleUpdateDto dto)
    {
        try
        {
            await service.UpdateRole(dto);
            return Ok();

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        
    }
}