using NEXORA.Application.Dto.Role;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace NEXORA.Application.Services;

public class RoleService(IRoleRepository repository):IRoleService
{
    public async Task<List<RoleDto>> GetAllRoles()
    {
      var roles = await repository.GetAllRoleAsync();
      return roles.Select(r => new RoleDto
      {
          Id = r.Id,
          Name = r.Name,
          Description = r.Description,
          NormalizedName = r.NormalizedName,
          IsActive = r.IsActive,
          IsDefault = r.IsDefault,
      }).ToList();
    }
}