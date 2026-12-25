
namespace NEXORA.Application.Dto.Employee;

public class EmployeeDto
{
    
    public string EmployeeCode { get; set; }
    public string FullName { get; set; }
    public string? Department { get; set; }
    public string WorkEmail { get; set; }
    public string? PersonalEmail { get; set; }
    public string Gender { get; set; }
    public DateOnly? DOB { get; set; }
    public DateOnly JoiningDate { get; set; }
    public string? Photo { get; set; }
    
    
}