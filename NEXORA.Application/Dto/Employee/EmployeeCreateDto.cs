using Microsoft.AspNetCore.Http;

namespace NEXORA.Application.Dto.Employee;

public class EmployeeCreateDto
{
    public string EmployeeCode { get; set; }
    public string FullName { get; set; }
    public string DepartmentId { get; set; }
    public string WorkEmail { get; set; }
    public string? PersonalEmail { get; set; }
    public string Gender { get; set; }
    public DateOnly? DOB { get; set; }
    public DateOnly JoiningDate { get; set; }
    
    public Guid? UserId { get; set; }
    
    public IFormFile? Photo { get; set; }
    public string? PhotoPath { get; set; }
    
}