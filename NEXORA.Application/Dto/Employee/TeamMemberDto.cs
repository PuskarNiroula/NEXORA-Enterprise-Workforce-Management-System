namespace NEXORA.Application.Dto.Employee;

public class TeamMemberDto
{
    public Guid EmployeeId { get; set; }
    public int TeamMemberId { get; set; }
    public string EmployeeName { get; set; }=String.Empty;
    public string? Email { get; set; }
    public string TeamRole { get; set; } = "Member";
}