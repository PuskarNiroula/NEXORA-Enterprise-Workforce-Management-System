using NEXORA.Application.Dto.Role;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface IRoleRepository
{
    
    public Task<List<Role>> GetAllRoleAsync();
    public Task<Role> GetRoleByIdAsync(string id);
    public Task CreateRoleAsync(RoleCreateDto dto);
    public Task UpdateRoleAsync(RoleUpdateDto dto);
    public Task ActivateRoleAsync(string id);
    public Task DeactivateRoleAsync(string id);
    public Task<List<Permission>> GetAllPermissionsAsync(string roleId);
    
    public Task RemoveAllPermissionsAsync(string roleId);
    public Task AssignPermissionToRole(string roleId, string permissionId);

    public Task<Role> GetSuperAdmin();

}