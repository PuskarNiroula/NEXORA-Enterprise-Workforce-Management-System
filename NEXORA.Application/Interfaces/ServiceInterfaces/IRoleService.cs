using NEXORA.Application.Dto.Role;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface IRoleService
{
    
    public Task<List<RoleDto>> GetAllRoles();
    
    
}