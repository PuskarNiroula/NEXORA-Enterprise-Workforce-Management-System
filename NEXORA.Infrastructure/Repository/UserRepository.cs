using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Dto.User;
using NEXORA.Application.Exception;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Infrastructure.Data;

namespace NEXORA.Infrastructure.Repository;

public class UserRepository(ApplicationDbContext context):IUserRepository
{
    public async Task<User> GetUserByEmailAsync(string email)
    {
        var user = await context.Users.Where(u => u.Email == email)
            .Select(u=>new User
            {
                Id = u.Id,
                Email = u.Email,
                FullName = u.FullName,
                PasswordHash = u.PasswordHash,
                
            })
            .FirstAsync();
        
        return user ?? throw new UserNotFoundException();
    }

    public async Task<User> CreateUser(User user)
    {
        await context.Users.AddAsync(user);
        return user;
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        return await context.Users.FindAsync(id);
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await
            context.Users.OrderBy(u=>u.FullName).ToListAsync();
    }

    public async Task<List<Role>> GetMyRolesAsync(Guid userId)
    {
       var rolesOfUser=await context.Roles.Join(
                context.UserRoles,
                role => role.Id,
                userRole => userRole.RoleId,
                (role, userRole) => new { role, userRole }

            )
            .Where(x => x.userRole.UserId == userId)
            .Select(x => x.role)
            .ToListAsync();
       
       return rolesOfUser.Select(rou=>new Role
       {
           Id = rou.Id.ToString(),
           Name = rou.Name,
           Description = rou.Description,
           NormalizedName = rou.NormalizedName,
           IsActive = rou.IsActive,
           IsDefault = rou.IsDefault,
       }).ToList();
       
    }

    public async Task RemoveAllRolesAsync(Guid userId)
    {
        context.UserRoles.RemoveRange(await context.UserRoles.Where(ur => ur.UserId == userId).ToListAsync());
    }

    public async Task AddRoleAsync(AddRoleDto dto)
    {
        var userRole = new IdentityUserRole<Guid>
        {
            UserId = Guid.Parse(dto.UserId),
            RoleId = Guid.Parse(dto.RoleId),
        };
        await context.UserRoles.AddAsync(userRole);
    }
}