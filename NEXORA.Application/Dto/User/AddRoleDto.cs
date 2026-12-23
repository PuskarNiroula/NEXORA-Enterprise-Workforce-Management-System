namespace NEXORA.Application.Dto.User;

public class AddRoleDto(string userId, string roleId)
{
    public string UserId { get; set; } = userId;
    public string RoleId { get; set; } = roleId;
}