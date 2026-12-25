using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Domain.Enums;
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
            EmploymentStatus = EmploymentStatus.Active,
            Gender = dto.Gender,
            JoiningDate = dto.JoiningDate,
            DepartmentId = Guid.Parse(dto.DepartmentId),
            UserId = dto.UserId,
        };
        
      await  context.Employees.AddAsync(employee);
    }

    public async Task<Employee?> GetEmployeeById(string employeeId)
    {
        return await context.Employees.FindAsync(Guid.Parse(employeeId));
    }

    public async Task<List<Employee>> GetEmployees()
    {
        return await context.Employees.Include(e=>e.Department).ToListAsync();
    }

    public async Task<Employee?> GetEmployeeByUserId(string userId)
    {
        return await context.Employees.Where(x => x.UserId==Guid.Parse(userId)).FirstOrDefaultAsync();
    }

    public async Task UpdateEmployee(EmployeeUpdateDto dto)
    {
        var employee = await context.Employees.FindAsync(dto.EmployeeId);
        employee.FullName = dto.FullName;
        employee.WorkEmail = dto.WorkEmail;
        employee.PersonalEmail = dto.PersonalEmail;
        employee.Gender = dto.Gender;
        employee.DOB = dto.Dob;
        employee.EmployeeCode = dto.EmployeeCode;
        
        if(dto.PhotoPath != null)
            employee.Image = dto.PhotoPath;
        
        await context.SaveChangesAsync();
        

    }
}