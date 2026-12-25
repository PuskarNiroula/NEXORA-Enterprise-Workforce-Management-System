using NEXORA.Application.Dto.Employee;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface IEmployeeRepository
{
    public Task CreateEmployee(EmployeeCreateDto employee);
    public Task<Employee?> GetEmployeeById(string employeeId);
    public Task<List<Employee>> GetEmployees();
    public Task<Employee?> GetEmployeeByUserId(string userId);
    public Task UpdateEmployee(EmployeeUpdateDto employee);
    
    
}