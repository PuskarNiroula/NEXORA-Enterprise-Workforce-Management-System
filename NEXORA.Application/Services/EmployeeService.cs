using Microsoft.AspNetCore.Identity;
using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Exception.Department;
using NEXORA.Application.Interfaces;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Services;

public class EmployeeService(
    IEmployeeRepository employeeRepository,
    IUserRepository userRepository,
    IDepartmentRepository departmentRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher<User> passwordHasher):IEmployeeService
{
    public async Task CreateEmployee(EmployeeCreateDto employee)
    {
       await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
          var user= await CreateUser(employee);
          employee.UserId=user.Id;
            await CreateEmployeeOnly(employee);

        });
    }

    public async Task<EmployeeDto> GetEmployeeById(string employeeId)
    {
       var employee = await employeeRepository.GetEmployeeById(employeeId);
       if(employee == null) throw new System.Exception("employee not found");
       return new EmployeeDto
       {
           FullName = employee.FullName,
           EmployeeCode = employee.EmployeeCode,
           WorkEmail = employee.WorkEmail,
           PersonalEmail = employee.PersonalEmail,
           DOB = employee.DOB,
           Gender = employee.Gender!,
           Photo = employee.Image,
           Department = employee.Department?.Name??"null",
       };
    }

    public async Task<List<EmployeeDto>> GetEmployees()
    {
        var employees = await employeeRepository.GetEmployees();
        return employees.Select(employee => new EmployeeDto
        {
            FullName = employee.FullName,
            EmployeeCode = employee.EmployeeCode,
            WorkEmail = employee.WorkEmail,
            PersonalEmail = employee.PersonalEmail,
            DOB = employee.DOB,
            Gender = employee.Gender!,
            Photo = employee.Image,
            Department = employee.Department?.Name??"null",
            
        }).ToList();

    }

    public Task<EmployeeDto> GetEmployeeByUserId(string userId)
    {
        throw new NotImplementedException();
    }

    private async Task<User> CreateUser(EmployeeCreateDto employee)
    {
        var user = new User
        {
            FullName = employee.FullName,
            MustChangePassword = true,
            Email = employee.WorkEmail
        };
        user.PasswordHash = passwordHasher.HashPassword(user,employee.WorkEmail);
        return await userRepository.CreateUser(user);
    }

    private async Task CreateEmployeeOnly(EmployeeCreateDto dto)
    {
        
        var department = await departmentRepository.GetDepartmentByIdAsync(Guid.Parse(dto.DepartmentId));
        if (department == null) throw new DepartmentNotFoundException(dto.DepartmentId);
        
       await employeeRepository.CreateEmployee(dto);

    }
}