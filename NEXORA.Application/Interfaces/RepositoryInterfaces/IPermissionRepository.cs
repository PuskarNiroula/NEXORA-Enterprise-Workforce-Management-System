using NEXORA.Application.Dto.Role;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface IPermissionRepository
{
    public Task<Permission> GetPermissionById(string id);
    public Task<List<Permission>> GetAllPermission();
    public Task<Permission?> GetPermissionByName(string name);
    public Task<Permission> AddPermission(PermissionCreateDto dto);
}