using NEXORA.Application.Dto.Employee;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface ITeamMemberRepository
{
    public Task<List<TeamMemberDto>> GetTeamMembers(int teamId);
    public Task<List<EmployeeWithTeamDto>> GetAllTeamAndMembers();
}