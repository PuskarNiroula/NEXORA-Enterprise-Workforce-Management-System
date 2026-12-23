using Microsoft.AspNetCore.Mvc;
using Nexora.Api.RequestModel;
using Nexora.Api.ViewModel;
using NEXORA.Application.Dto.User;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace Nexora.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UserController(IUserService userService):ControllerBase
{
    public async Task<IActionResult> Get() {
        try {
            var users = await userService.GetAllUsers();
            var responseModel = users.Select(u=>new UserResponseModel {
                Name = u.Name,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Id = u.Id
            }).ToList();
            
            return Ok(responseModel);
            
        }catch(Exception ex) {
            return BadRequest(ex.Message);
        }
        
    }

    [HttpGet("roles/{id}")]
    public async Task<IActionResult> Roles(string id)
    {
        try
        {
            var roles = await userService.GetMyRoles(id);
            return Ok(roles);

        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    } 
    
    [HttpPost("roles/{id}/assign")]
    public async Task<IActionResult> AssignRole([FromBody] RoleAssignRequestModel model)
    {
        try
        {
            if (model.RoleIds == null || !model.RoleIds.Any() || String.IsNullOrEmpty(model.UserId))
                throw new Exception("Please select any role or user");


            var assignRoleDto = new AssignRoleDto
            {
                UserId = model.UserId,
                RoleIds = model.RoleIds
            };

            await userService.AssignRole(assignRoleDto);
            return Ok();


        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }


}