using NEXORA.Application.Dto.Employee;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface IEmployeeRepository
{
    public Task CreateEmployee(EmployeeCreateDto employee);
    
}