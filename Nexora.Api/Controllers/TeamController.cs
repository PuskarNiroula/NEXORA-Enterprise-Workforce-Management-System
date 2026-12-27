using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexora.Api.ViewModel.Team;
using NEXORA.Application.Dto.Team;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace Nexora.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/team/[action]")]
public class TeamController(ITeamService service):ControllerBase
{

    public async Task<IActionResult> Index()
    {
        try
        {
            var teams = await service.GetAllTeams();
            var response = teams.Select(t => new TeamViewModel()
            {
                TeamId = t.TeamId,
                DepartmentName = t.DepartmentName,
                TeamName = t.TeamName,
                Status = t.Status,
            }).ToList();
                
            return Ok(response);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {

        try
        {
            if(id<1) throw new Exception("id must be greater than 0");
           var dto= await service.Get(id);
           var response = new TeamViewModel()
           {
               TeamId = dto.TeamId,
               DepartmentName = dto.DepartmentName,
               TeamName = dto.TeamName,
               Status = dto.Status,
               DepartmentId = dto.DepartmentId,
           };
           return Ok(response);
        }catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
        
        
    }

    [HttpPost]
    public async Task<IActionResult> Store(TeamCreateDto dto)
    {
        try
        {
           await service.CreateTeam(dto);
            return Ok(new
            {
                Message = "Team created successfully."
            });
        }
        catch (Exception ex)
        {
            
            return BadRequest(ex.InnerException?.Message?? ex.Message);
        }
        
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TeamUpdateDto dto)
    {
        try
        {
            if(id<1) throw new Exception("id must be greater than 0");
            if (id != dto.TeamId)
                throw new Exception("something made the id mismatch with the department id contact with the support");
            await service.UpdateTeam(dto);
            return Ok(new
            {
                Message = "Team updated successfully."
            });

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        
        
       
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Activate(int id)
    {
        try
        {
            if(id<1) throw new Exception("Id cannot be less than 1");
            await service.ActivateTeam(id);
            return Ok("Team activated successfully");
        }catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPatch("{id}")]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            if(id<1) throw new Exception("Id cannot be less than 1");
            await service.DeactivateTeam(id);
            return Ok("Team activated successfully");
        }catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }


    
    
    
}