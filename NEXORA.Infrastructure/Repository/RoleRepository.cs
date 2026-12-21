using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Dto.Role;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Infrastructure.Data;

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

    public Task CreateRoleAsync(RoleDto dto)
    {
        throw new NotImplementedException();
    }

    public Task UpdateRoleAsync(RoleDto dto)
    {
        throw new NotImplementedException();
    }

    public Task ActivateRoleAsync(string id)
    {
        throw new NotImplementedException();
    }

    public Task DeactivateRoleAsync(string id)
    {
        throw new NotImplementedException();
    }
}