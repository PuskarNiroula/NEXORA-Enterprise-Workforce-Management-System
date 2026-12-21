namespace NEXORA.Infrastructure.Models;

using Microsoft.AspNetCore.Identity;

public class RoleDbModel : IdentityRole<Guid>
{
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDefault { get; set; } = false;

    public ICollection<RolePermissionDbModel> RolePermissions { get; set; } = new List<RolePermissionDbModel>();
}