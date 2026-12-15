using NEXORA.Application.Dto.Team;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface ITeamService
{
    
    public Task<TeamDto> Get(int teamId);
    public Task<List<TeamDto>> GetAllTeams();
    public Task CreateTeam(TeamCreateDto dto);
    public Task UpdateTeam(TeamUpdateDto dto);
    public Task ActivateTeam(int teamId);
    public Task DeactivateTeam(int teamId);
}