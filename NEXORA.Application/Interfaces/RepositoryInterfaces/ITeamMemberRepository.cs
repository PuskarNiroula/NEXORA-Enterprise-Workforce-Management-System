using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Dto.Team;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface ITeamMemberRepository
{
    public Task<List<TeamMemberDto>> GetTeamMembers(int teamId);
    public Task<List<EmployeeWithTeamDto>> GetAllTeamAndMembers();
    public Task<List<AvailableTeamEmployeeDto>> GetAvailableEmployees();
    public Task AddMember(int teamId, Guid employeeId);
    public Task ChangeTeamLead(int teamId, Guid employeeId);
    public Task RemoveMember(int teamId, Guid employeeId);
    public Task RemoveTeamLead(int teamId, Guid teamLeadId, Guid newTeamLeadId);
}