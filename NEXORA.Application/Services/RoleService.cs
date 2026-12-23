using NEXORA.Application.Dto.Role;
using NEXORA.Application.Interfaces;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Services;

public class RoleService(
    IRoleRepository repository,
    IPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork
    ):IRoleService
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

    public async Task<List<PermissionDto>> GetAllPermission(string id)
    {
       var permissions= await repository.GetAllPermissionsAsync(id);

       return permissions.Select(x => new PermissionDto
       {
           Id = x.Id.ToString(),
           Name = x.Name,
           Description = x.Description,
           Module = x.Module,
       }).ToList();


    }

    public async Task UpdatePermission(PermissionUpdateDto dto)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await ValidateForSuperAdmin(dto.Id);
            await RemoveAllOlderPermissions(dto.Id);
            foreach (var permission in dto.Permissions)
            {
                var permissionRow = await GetPermissionRow(permission);
                await AssignPermissionToRole(dto.Id, permissionRow.Id.ToString());
            }

        });
    }

  


    private async Task<Permission> GetPermissionRow(string name)
    {
           return await permissionRepository.GetPermissionByName(name)??await CreateNewPermission(name);
    }

    private async Task<Permission> CreateNewPermission(string name)
    {
        PermissionCreateDto dto = new PermissionCreateDto
        {
            Name = name,
            Description = "",
            Module = name.Split('.')[0]
        };

        return await permissionRepository.AddPermission(dto);
        
    }

    private async Task RemoveAllOlderPermissions(string roleId)
    {
        await repository.RemoveAllPermissionsAsync(roleId);
    }

    private async Task AssignPermissionToRole(string roleId, string permissionId)
    {
       await repository.AssignPermissionToRole(roleId, permissionId);
    }

    private async Task ValidateForSuperAdmin(string roleId)
    {
        var superAdmin = await repository.GetSuperAdmin();
        if(superAdmin.Id ==  roleId)
            throw new System.Exception("Cannot update Permissions of Super Admin");
    }
    
}