using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Services;

public class TeamMemberService(
    ITeamMemberRepository repository,
    ITeamRepository teamRepository):ITeamMemberService
{
    public async Task<List<TeamMemberDto>> GetMyTeamMembers(int teamId)
    {
        return await repository.GetTeamMembers(teamId);

    }

    public async Task<List<EmployeeWithTeamDto>> GetAllTeamAndMembers()
    {
       return await  repository.GetAllTeamAndMembers();
    }

    public Task<List<AvailableTeamEmployeeDto>> GetAvailableEmployees()
    {
        return repository.GetAvailableEmployees();
    }

    public async Task AddMember(int teamId, Guid employeeId)
    {
        var team = await GetTeam(teamId);
        if (employeeId == Guid.Empty)
            throw new InvalidOperationException("A valid employee is required.");

        var availableEmployees = await repository.GetAvailableEmployees();
        if (!availableEmployees.Any(employee => employee.EmployeeId == employeeId))
            throw new InvalidOperationException(
                "The employee must exist, be active, and not already be assigned to a team.");

        var members = await repository.GetTeamMembers(teamId);
        if (members.Count > 0 &&
            (team.TeamLead == null ||
             members.All(member => member.EmployeeId != team.TeamLead)))
            throw new InvalidOperationException(
                "This team must have a current Team Lead before additional members can be added.");

        await repository.AddMember(teamId, employeeId);
    }

    public async Task ChangeTeamLead(int teamId, Guid employeeId)
    {
        var team = await GetTeam(teamId);
        var members = await repository.GetTeamMembers(teamId);

        if (team.TeamLead == null ||
            members.All(member => member.EmployeeId != team.TeamLead))
            throw new InvalidOperationException(
                "This team does not currently have a valid Team Lead.");

        if (members.All(member => member.EmployeeId != employeeId))
            throw new InvalidOperationException(
                "The new Team Lead must already be a member of this team.");

        if (team.TeamLead == employeeId)
            throw new InvalidOperationException(
                "The selected employee is already the Team Lead.");

        await repository.ChangeTeamLead(teamId, employeeId);
    }

    public async Task RemoveMember(int teamId, Guid employeeId)
    {
        var team = await GetTeam(teamId);
        var members = await repository.GetTeamMembers(teamId);
        var member = members.SingleOrDefault(item => item.EmployeeId == employeeId);

        if (member == null)
            throw new KeyNotFoundException("Team member not found.");

        if (team.TeamLead == employeeId)
            throw new InvalidOperationException(
                "The Team Lead cannot be removed directly. Change the Team Lead first.");

        await repository.RemoveMember(teamId, employeeId);
    }

    public async Task RemoveTeamLead(int teamId, Guid teamLeadId, Guid newTeamLeadId)
    {
        var team = await GetTeam(teamId);
        var members = await repository.GetTeamMembers(teamId);

        if (team.TeamLead != teamLeadId ||
            members.All(member => member.EmployeeId != teamLeadId))
            throw new InvalidOperationException(
                "The selected employee is not the current Team Lead.");

        if (members.Count < 2)
            throw new InvalidOperationException(
                "The Team Lead cannot be removed because no other team member is available to replace them.");

        if (teamLeadId == newTeamLeadId ||
            members.All(member => member.EmployeeId != newTeamLeadId))
            throw new InvalidOperationException(
                "Select a different existing team member to become the new Team Lead.");

        await repository.RemoveTeamLead(teamId, teamLeadId, newTeamLeadId);
    }

    private async Task<Team> GetTeam(int teamId)
    {
        if (teamId < 1)
            throw new InvalidOperationException("Team ID must be greater than zero.");

        return await teamRepository.GetTeam(teamId);
    }
}