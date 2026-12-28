using NEXORA.Application.Dto.Employee;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface ITeamMemberService
{
    public Task<List<TeamMemberDto>> GetMyTeamMembers(int teamId);
    public Task<List<EmployeeWithTeamDto>> GetAllTeamAndMembers();
    public Task<List<AvailableTeamEmployeeDto>> GetAvailableEmployees();
    public Task AddMember(int teamId, Guid employeeId);
    public Task ChangeTeamLead(int teamId, Guid employeeId);
    public Task RemoveMember(int teamId, Guid employeeId);
    public Task RemoveTeamLead(int teamId, Guid teamLeadId, Guid newTeamLeadId);
}