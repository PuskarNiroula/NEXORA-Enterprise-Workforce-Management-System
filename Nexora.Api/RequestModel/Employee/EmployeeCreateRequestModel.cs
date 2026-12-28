namespace Nexora.Api.RequestModel.Employee;


public class EmployeeCreateRequestModel
{
    public string FullName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string WorkEmail { get; set; } = string.Empty;
    public string? PersonalEmail { get; set; }
    public string? Gender { get; set; }
    public string DepartmentId { get; set; } = string.Empty;

    public DateOnly? DOB { get; set; }
    public DateOnly JoiningDate { get; set; }

    public IFormFile? Photo { get; set; }
}