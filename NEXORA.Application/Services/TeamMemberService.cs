using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace NEXORA.Application.Services;

public class TeamMemberService(ITeamMemberRepository repository):ITeamMemberService
{
    public async Task<List<TeamMemberDto>> GetMyTeamMembers(int teamId)
    {
        return await repository.GetTeamMembers(teamId);

    }

    public async Task<List<EmployeeWithTeamDto>> GetAllTeamAndMembers()
    {
       return await  repository.GetAllTeamAndMembers();
    }
}