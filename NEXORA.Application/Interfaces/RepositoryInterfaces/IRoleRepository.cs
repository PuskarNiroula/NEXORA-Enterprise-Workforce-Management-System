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
    
}