namespace NEXORA.Infrastructure.Models;

using NEXORA.Domain.Entities;

public class RolePermissionDbModel
{
    public Guid RoleId { get; set; }

    public RoleDbModel Role { get; set; } = null!;

    public Guid PermissionId { get; set; }

    public Permission Permission { get; set; } = null!;
}