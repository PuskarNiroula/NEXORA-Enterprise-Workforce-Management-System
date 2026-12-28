namespace NEXORA.Application.Dto.Employee;

public class EmployeeWithTeamDto:TeamMemberDto
{
    public string TeamName { get; set; }=string.Empty;
}