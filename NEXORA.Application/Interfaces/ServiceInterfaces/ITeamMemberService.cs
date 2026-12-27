using NEXORA.Application.Dto.Employee;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface ITeamMemberService
{
    
    public Task<List<TeamMemberDto>> GetMyTeamMembers(int teamId);
    public Task<List<EmployeeWithTeamDto>> GetAllTeamAndMembers();
    
    
}