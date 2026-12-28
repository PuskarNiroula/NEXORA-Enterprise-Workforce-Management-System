namespace NEXORA.Application.Dto.Employee;

public class AvailableTeamEmployeeDto
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? Email { get; set; }
}
