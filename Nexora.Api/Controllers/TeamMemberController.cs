using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace Nexora.Api.Controllers;
[Authorize]
[ApiController]
[Route("api/team-member")]
public class TeamMemberController(ITeamMemberService service):ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> ViewTeamAndMembers()
    {

        try
        {
          var teamAndMembers=await  service.GetAllTeamAndMembers();
          return Ok(teamAndMembers);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
            
        }
    }

    [HttpGet("{teamId}")]
    public async Task<IActionResult> GetTeamMembers(int teamId)
    {
        try
        {
            var members = await service.GetMyTeamMembers(teamId);
            return Ok(members);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
}