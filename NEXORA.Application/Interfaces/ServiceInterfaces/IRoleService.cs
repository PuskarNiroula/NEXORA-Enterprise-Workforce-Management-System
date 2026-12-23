using NEXORA.Application.Dto.Role;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface IRoleService
{
    
    public Task<List<RoleDto>> GetAllRoles();
    
    public Task CreateRole(RoleCreateDto dto);
    public Task<Role> GetRoleById(string id);
    public Task UpdateRole(RoleUpdateDto dto);
    
    public Task<List<PermissionDto>> GetAllPermission(string id);
    
    public Task UpdatePermission(PermissionUpdateDto dto);
    

    
    
}