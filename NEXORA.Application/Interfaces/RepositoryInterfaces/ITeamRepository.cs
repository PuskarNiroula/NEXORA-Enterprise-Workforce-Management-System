using NEXORA.Application.Dto.Team;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface ITeamRepository
{
    
    public Task<List<TeamDto>> GetAllTeam();
    public Task CreateAsync(TeamCreateDto team);
    public Task UpdateAsync(TeamUpdateDto team);
    public Task ActivateAsync(int teamId);
    public Task DeactivateAsync(int teamId);
    
    public Task<Team> GetTeam(int teamId);
}