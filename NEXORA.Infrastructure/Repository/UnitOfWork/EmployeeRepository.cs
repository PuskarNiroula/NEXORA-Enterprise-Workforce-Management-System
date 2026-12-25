using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Infrastructure.Data;

namespace NEXORA.Infrastructure.Repository.UnitOfWork;

public class EmployeeRepository(ApplicationDbContext context):IEmployeeRepository
{
    public async Task CreateEmployee(EmployeeCreateDto dto)
    {
        var employee = new Employee
        {
            EmployeeCode = dto.EmployeeCode,
            FullName = dto.FullName,
            WorkEmail = dto.WorkEmail,
            PersonalEmail = dto.PersonalEmail,
            DOB = dto.DOB,
            Gender = dto.Gender,
            JoiningDate = dto.JoiningDate,
            DepartmentId = Guid.Parse(dto.DepartmentId),
            UserId = dto.UserId,
        };
        
      await  context.Employees.AddAsync(employee);
    }
}