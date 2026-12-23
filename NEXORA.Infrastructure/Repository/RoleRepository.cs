using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Dto.Role;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Infrastructure.Data;
using NEXORA.Infrastructure.Models;

namespace NEXORA.Infrastructure.Repository;

public class RoleRepository(ApplicationDbContext context):IRoleRepository
{
    public async Task<List<Role>> GetAllRoleAsync()
    {
        var roles= await context.Roles.ToListAsync();
        return roles.Select(n => new Role
        {
            Id = n.Id.ToString(),
            Name = n.Name,
            NormalizedName = n.NormalizedName,
            Description = n.Description,
            IsActive = n.IsActive,
            IsDefault = n.IsDefault
        }).ToList();

    }

    public async Task<Role> GetRoleByIdAsync(string id)
    {
        var role = await context.Roles.FirstOrDefaultAsync(n => n.Id.ToString() == id);

        return role == null
            ? throw new Exception("Role Not Found")
            : new Role
            {
                Id = role.Id.ToString(),
                Name = role.Name,
                NormalizedName = role.NormalizedName,
                Description = role.Description,
            };
    }

    public async Task CreateRoleAsync(RoleCreateDto dto)
    {
        var role =await context.Roles.
            Where(x=>x.NormalizedName == dto.NormalizedName)
            .FirstOrDefaultAsync();
        
        if (role != null) throw new Exception("Role Already Exists");

        var roleDbModel = new RoleDbModel
        {
            Name = dto.Name,
            NormalizedName = dto.NormalizedName,
            Description = dto.Description,
            IsActive = true,
            IsDefault = false
        };
        context.Roles.Add(roleDbModel);
        await context.SaveChangesAsync();

    }

    public async Task UpdateRoleAsync(RoleUpdateDto dto)
    {
        var role = context.Roles.FirstOrDefault(n => n.Id.ToString() == dto.Id);
        if(role == null) throw new Exception("Role Not Found");
        var duplicateRole = await context.Roles.
            Where(x=>x.NormalizedName == dto.NormalizedName).
            Where(x=>x.Id.ToString() != dto.Id.ToString()).
            FirstOrDefaultAsync();
        if (duplicateRole != null) throw new Exception("Role Already Exists");
        
        role.Name = dto.Name;
        role.NormalizedName = dto.NormalizedName;
        role.Description = dto.Description;
        
        await context.SaveChangesAsync();
        
    }

    public async Task ActivateRoleAsync(string id)
    {
        var role  = context.Roles.FirstOrDefault(n => n.Id.ToString() == id);
        if (role == null) throw new Exception("Role Not Found");
        role.IsActive = true;
         await context.SaveChangesAsync();
    }

    public async Task DeactivateRoleAsync(string id)
    {
        var role  = context.Roles.FirstOrDefault(n => n.Id.ToString() == id);
        if (role == null) throw new Exception("Role Not Found");
        role.IsActive=false;
        await context.SaveChangesAsync();
    }

    public async Task<List<Permission>> GetAllPermissionsAsync(string roleId)
    {
        var id = Guid.Parse(roleId);
        return await context.RolePermissions.
            Where(x => x.RoleId == id).Include(x => x.Permission)
            .Select(x => x.Permission).ToListAsync();
        
    }

    public async Task RemoveAllPermissionsAsync(string roleId)
    {
        await context.RolePermissions.Where(x => x.RoleId == Guid.Parse(roleId)).ExecuteDeleteAsync();
    }

    public async Task AssignPermissionToRole(string roleId, string permissionId)
    {
        var rolePermission = new RolePermissionDbModel
        {
            RoleId = Guid.Parse(roleId),
            PermissionId = Guid.Parse(permissionId)
        };
       await context.RolePermissions.AddAsync(rolePermission);
    }

    public async Task<Role> GetSuperAdmin()
    {
        var role= await context.Roles.
            Where(role=>role.NormalizedName == "SUPERADMIN").FirstAsync()??throw new Exception("Role Not Found");
        return new Role
        {
            Id = role.Id.ToString(),
            Name = role.Name,
            NormalizedName = role.NormalizedName,
            Description = role.Description,
        };
    }
}