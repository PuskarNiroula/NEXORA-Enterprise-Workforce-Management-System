using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Interfaces.Authorization;
using NEXORA.Infrastructure.Data;

namespace NEXORA.Infrastructure.Authorization;


public class PermissionService(ApplicationDbContext context) : IPermissionService
{
    public async Task<bool> UserHasPermissionAsync(
        Guid userId,
        string permission)
    {
        return await (
            from userRole in context.UserRoles
            join rolePermission in context.RolePermissions
                on userRole.RoleId equals rolePermission.RoleId
            join p in context.Permissions
                on rolePermission.PermissionId equals p.Id
            where userRole.UserId == userId
                  && p.Name == permission
            select p.Id
        ).AnyAsync();
    }
}