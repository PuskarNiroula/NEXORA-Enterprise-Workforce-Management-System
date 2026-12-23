using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Dto.Role;
using NEXORA.Application.Exception.Role;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Infrastructure.Data;
using NEXORA.Infrastructure.Models;

namespace NEXORA.Infrastructure.Repository;

public class PermissionRepository(ApplicationDbContext context):IPermissionRepository
{
    public async Task<Permission> GetPermissionById(string id)
    {
       return await context.Permissions.FindAsync(id)?? throw new PermissionNotFoundException("Permission not found");
    }

    public async Task<List<Permission>> GetAllPermission()
    {
        return await context.Permissions.ToListAsync();
    }

    public async Task<Permission?> GetPermissionByName(string name)
    {
       return await context.Permissions.FirstOrDefaultAsync(p=>p.Name == name);
    }


    public async Task<Permission> AddPermission(PermissionCreateDto dto)
    {
        var newPermission = new Permission
        {
            Name = dto.Name,
            Description = dto.Description,
            Module = dto.Module,
        };
         context.Permissions.Add(newPermission);
         await AssignPermissionToSuperAdmin(newPermission.Id);
         return newPermission;
    }
    
    private async Task AssignPermissionToSuperAdmin(Guid permissionId)
    {
        var superAdmin= await  context.Roles.Where(role => role.NormalizedName == "SUPERADMIN").FirstOrDefaultAsync();
        if (superAdmin == null) throw new Exception("SuperAdmin not found please contact the supper team of this software");
        var roleToPermission = new RolePermissionDbModel
        {
            RoleId = superAdmin.Id,
            PermissionId =permissionId
        };
        context.RolePermissions.Add(roleToPermission);
       
        

    }
}