using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NEXORA.Application.Dto.Team;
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
            if (teamId < 1)
                return BadRequest(new { message = "Team ID must be greater than zero." });

            var members = await service.GetMyTeamMembers(teamId);
            return Ok(members);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableEmployees()
    {
        return Ok(await service.GetAvailableEmployees());
    }

    [HttpPost("{teamId:int}")]
    public async Task<IActionResult> AddMember(int teamId, AddTeamMemberDto request)
    {
        if (teamId < 1 || request.EmployeeId == Guid.Empty)
            return BadRequest(new { message = "A valid team and employee are required." });

        try
        {
            await service.AddMember(teamId, request.EmployeeId);
            return Ok(new { message = "Employee added to the team." });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{teamId:int}/team-lead")]
    public async Task<IActionResult> ChangeTeamLead(
        int teamId,
        ChangeTeamLeadDto request)
    {
        if (teamId < 1 || request.EmployeeId == Guid.Empty)
            return BadRequest(new { message = "A valid team and employee are required." });

        try
        {
            await service.ChangeTeamLead(teamId, request.EmployeeId);
            return Ok(new { message = "Team Lead changed successfully." });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{teamId:int}/{employeeId:guid}")]
    public async Task<IActionResult> RemoveMember(int teamId, Guid employeeId)
    {
        if (teamId < 1 || employeeId == Guid.Empty)
            return BadRequest(new { message = "A valid team and employee are required." });

        try
        {
            await service.RemoveMember(teamId, employeeId);
            return Ok(new { message = "Employee removed from the team." });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPost("{teamId:int}/{teamLeadId:guid}/remove-team-lead")]
    public async Task<IActionResult> RemoveTeamLead(
        int teamId,
        Guid teamLeadId,
        ChangeTeamLeadDto request)
    {
        if (teamId < 1 || teamLeadId == Guid.Empty ||
            request.EmployeeId == Guid.Empty)
            return BadRequest(new { message = "A valid team and both employees are required." });

        try
        {
            await service.RemoveTeamLead(
                teamId,
                teamLeadId,
                request.EmployeeId);
            return Ok(new
            {
                message = "Team Lead changed and previous Team Lead removed."
            });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }
}