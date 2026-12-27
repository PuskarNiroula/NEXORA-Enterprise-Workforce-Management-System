namespace NEXORA.Application.Dto.Employee;

public class TeamMemberDto
{
    public Guid EmployeeId { get; set; }
    public int TeamMemberId { get; set; }
    public string EmployeeName { get; set; }=String.Empty;
}