using NEXORA.Application.Dto.Employee;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface IEmployeeService
{
    public Task CreateEmployee(EmployeeCreateDto employee);
}