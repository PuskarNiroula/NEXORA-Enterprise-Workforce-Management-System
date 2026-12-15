using NEXORA.Application.Dto.Team;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace NEXORA.Application.Services;


public class TeamService(ITeamRepository repository):ITeamService
{
    public async Task<TeamDto> Get(int teamId)
    {
       var team = await repository.GetTeam(teamId);
       var dto= new TeamDto(
           teamId: team.TeamId,
           teamName: team.Name,
           departmentName: team.Department.Name??"",
           status:team.Status.ToString()
       )
       {
           DepartmentId = team.DepartmentId
       };
       return dto;

    }

    public async Task<List<TeamDto>> GetAllTeams()
    {
        return await repository.GetAllTeam();
    }

    public async Task CreateTeam(TeamCreateDto dto)
    {
         await repository.CreateAsync(dto);
    }

    public async Task UpdateTeam(TeamUpdateDto dto)
    {
        await repository.UpdateAsync(dto);
    }

    public async Task ActivateTeam(int teamId)
    {
        await repository.ActivateAsync(teamId);
    }

    public async Task DeactivateTeam(int teamId)
    {
        await repository.DeactivateAsync(teamId);
    }
}