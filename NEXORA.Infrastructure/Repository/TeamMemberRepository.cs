using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Infrastructure.Data;

namespace NEXORA.Infrastructure.Repository;

public class TeamMemberRepository(ApplicationDbContext context):ITeamMemberRepository
{
    public async Task<List<TeamMemberDto>> GetTeamMembers(int teamId)
    {

        return await context.TeamMembers.Where(tm => tm.TeamId == teamId)
            .Include(tm => tm.Employee)
            .Select(tm => new TeamMemberDto
                {
                    TeamMemberId = tm.Id,
                    EmployeeName = tm.Employee.FullName,
                    EmployeeId = tm.Employee.EmployeeId
                }
            ).ToListAsync();

    }

    public async Task<List<EmployeeWithTeamDto>> GetAllTeamAndMembers()
    {
        return await context.TeamMembers
            .Include(tm => tm.Employee)
            .Include(tm => tm.Team)
            .OrderBy(tm=>tm.Team.TeamId)
            .Select(tm => new EmployeeWithTeamDto
                {
                    TeamMemberId = tm.Id,
                    EmployeeName = tm.Employee.FullName,
                    EmployeeId = tm.Employee.EmployeeId,
                    TeamName = tm.Team.Name
                }
            ).ToListAsync();
    }
}