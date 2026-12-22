using NEXORA.Application.Dto.Role;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;
using NEXORA.Domain.Entities;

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

    public async Task CreateRole(RoleCreateDto dto)
    {
        if (dto.Name == " "||dto.Name == null||dto.Name.Trim()=="")
        {
            throw new System.Exception("Name cannot be empty");
        }
        await repository.CreateRoleAsync(dto);
        
    }

    public async Task<Role> GetRoleById(string id)
    {
       var roleDbModel= await repository.GetRoleByIdAsync(id);
       return new Role
       {
           Id = roleDbModel.Id,
           Name = roleDbModel.Name,
           Description = roleDbModel.Description,
           NormalizedName = roleDbModel.NormalizedName,
           IsActive = roleDbModel.IsActive,
       };

    }

    public async Task UpdateRole(RoleUpdateDto dto)
    {
        
        await repository.UpdateRoleAsync(dto);
        
        
    }
    
}