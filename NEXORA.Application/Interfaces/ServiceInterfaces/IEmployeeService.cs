using NEXORA.Application.Dto.Employee;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface IEmployeeService
{
    public Task CreateEmployee(EmployeeCreateDto employee);
    public Task<EmployeeDto> GetEmployeeById(string employeeId);
    public Task<List<EmployeeDto>> GetEmployees();
    public Task<EmployeeDto> GetEmployeeByUserId(string userId);
    public Task Update(EmployeeUpdateDto dto);
}