using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Domain.Enums;
using NEXORA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Dto.Team;

namespace NEXORA.Infrastructure.Repository;

public class TeamRepository(ApplicationDbContext context) : ITeamRepository
{
    public Task<List<TeamDto>> GetAllTeam()
    {
        var teams = context.Teams.AsNoTracking().
            Select(t=>new TeamDto
            (
                t.TeamId,
                t.Name,
                t.Department.Name,
                t.Status.ToString()
            )).ToListAsync();
        return teams;
    }

    public async Task CreateAsync(TeamCreateDto team)
    {
        var teamEntity = new Team
        {
            Name = team.Name,
            DepartmentId = team.DepartmentId,
            Status = TeamStatusEnum.Active
        };

        context.Teams.Add(teamEntity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TeamUpdateDto team)
    {
        var teamEntity = await context.Teams
            .FirstOrDefaultAsync(x => x.TeamId == team.TeamId);

        if (teamEntity == null)
            throw new KeyNotFoundException("Team not found");

        teamEntity.Name = team.Name;
        teamEntity.DepartmentId = team.DepartmentId;

        await context.SaveChangesAsync();
    }

    public async Task ActivateAsync(int teamId)
    {
        var team = await context.Teams
            .FirstOrDefaultAsync(x => x.TeamId == teamId);

        if (team == null)
            throw new KeyNotFoundException("Team not found");

        team.Status = TeamStatusEnum.Active;

        await context.SaveChangesAsync();
    }

    public async Task DeactivateAsync(int teamId)
    {
        var team = await context.Teams
            .FirstOrDefaultAsync(x => x.TeamId == teamId);

        if (team == null)
            throw new KeyNotFoundException("Team not found");

        team.Status = TeamStatusEnum.Inactive;

        await context.SaveChangesAsync();
    }

    public async Task<Team> GetTeam(int teamId)
    {
        return await context.Teams.
                   Include(x=>x.Department)
                   .FirstAsync(x => x.TeamId == teamId)??throw new KeyNotFoundException("Team not found"); 
              
        
    }
}