using Microsoft.AspNetCore.Http;

namespace NEXORA.Application.Dto.Employee;

public class EmployeeUpdateDto
{
    
        public Guid EmployeeId { get; set; }
        public string FullName { get; set; }
        public string EmployeeCode { get; set; }
        public string WorkEmail { get; set; }
        public string? PersonalEmail { get; set; }
        public DateOnly? Dob { get; set; }
        public string Gender { get; set; }
        public IFormFile? Photo { get; set; }
        public string? PhotoPath { get; set; }
    
}