using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Dto.Team;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Domain.Enums;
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
                    EmployeeId = tm.Employee.EmployeeId,
                    Email = tm.Employee.WorkEmail,
                    TeamRole = tm.Team.TeamLead == tm.MemberId ? "Team Lead" : "Member"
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

    public Task<List<AvailableTeamEmployeeDto>> GetAvailableEmployees()
    {
        return context.Employees
            .AsNoTracking()
            .Where(employee =>
                !employee.IsDeleted &&
                employee.EmploymentStatus == EmploymentStatus.Active &&
                !context.TeamMembers.Any(member => member.MemberId == employee.EmployeeId))
            .OrderBy(employee => employee.FullName)
            .Select(employee => new AvailableTeamEmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.FullName,
                Email = employee.WorkEmail
            })
            .ToListAsync();
    }

    public async Task AddMember(int teamId, Guid employeeId)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var team = await GetLockedTeam(teamId);
            var employee = await context.Employees
                .SingleOrDefaultAsync(item => item.EmployeeId == employeeId);

            if (employee == null || employee.IsDeleted)
                throw new KeyNotFoundException("Employee not found.");

            if (employee.EmploymentStatus != EmploymentStatus.Active)
                throw new InvalidOperationException(
                    "Only active employees can be assigned to a team.");

            if (await context.TeamMembers.AnyAsync(member =>
                    member.MemberId == employeeId))
                throw new InvalidOperationException(
                    "This employee is already assigned to a team.");

            var hasMembers = await context.TeamMembers
                .AnyAsync(member => member.TeamId == teamId);

            if (hasMembers && team.TeamLead == null)
                throw new InvalidOperationException(
                    "This team has members but no Team Lead. Assign a Team Lead before adding members.");

            context.TeamMembers.Add(new TeamMember
            {
                TeamId = teamId,
                MemberId = employeeId
            });

            if (!hasMembers)
                team.TeamLead = employeeId;

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            await transaction.RollbackAsync();
            throw new InvalidOperationException(
                "This employee is already assigned to a team.", exception);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task ChangeTeamLead(int teamId, Guid employeeId)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var team = await GetLockedTeam(teamId);
            var isMember = await context.TeamMembers.AnyAsync(member =>
                member.TeamId == teamId && member.MemberId == employeeId);

            if (!isMember)
                throw new InvalidOperationException(
                    "The new Team Lead must already be a member of this team.");

            if (team.TeamLead == null)
                throw new InvalidOperationException(
                    "This team does not currently have a Team Lead.");

            team.TeamLead = employeeId;
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task RemoveMember(int teamId, Guid employeeId)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var team = await GetLockedTeam(teamId);
            var member = await context.TeamMembers.SingleOrDefaultAsync(item =>
                item.TeamId == teamId && item.MemberId == employeeId);

            if (member == null)
                throw new KeyNotFoundException("Team member not found.");

            if (team.TeamLead == employeeId)
                throw new InvalidOperationException(
                    "The Team Lead cannot be removed directly. Change the Team Lead first.");

            context.TeamMembers.Remove(member);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task RemoveTeamLead(int teamId, Guid teamLeadId, Guid newTeamLeadId)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var team = await GetLockedTeam(teamId);

            if (team.TeamLead != teamLeadId)
                throw new InvalidOperationException(
                    "The selected employee is not the current Team Lead.");

            if (teamLeadId == newTeamLeadId)
                throw new InvalidOperationException(
                    "Select a different team member to become the new Team Lead.");

            var newLeadIsMember = await context.TeamMembers.AnyAsync(member =>
                member.TeamId == teamId && member.MemberId == newTeamLeadId);

            if (!newLeadIsMember)
                throw new InvalidOperationException(
                    "The new Team Lead must already be a member of this team.");

            var previousLead = await context.TeamMembers.SingleOrDefaultAsync(member =>
                member.TeamId == teamId && member.MemberId == teamLeadId);

            if (previousLead == null)
                throw new InvalidOperationException(
                    "The current Team Lead is not a member of this team.");

            team.TeamLead = newTeamLeadId;
            await context.SaveChangesAsync();

            context.TeamMembers.Remove(previousLead);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task<Team> GetLockedTeam(int teamId)
    {
        var team = await context.Teams
            .FromSqlInterpolated(
                $"SELECT * FROM [team] WITH (UPDLOCK, HOLDLOCK) WHERE [TeamId] = {teamId}")
            .SingleOrDefaultAsync();

        return team ?? throw new KeyNotFoundException("Team not found.");
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        for (var current = exception.InnerException; current != null; current = current.InnerException)
        {
            if (current is SqlException { Number: 2601 or 2627 })
                return true;
        }

        return false;
    }
}