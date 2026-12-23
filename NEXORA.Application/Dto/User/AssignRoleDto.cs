namespace NEXORA.Application.Dto.User;

public class AssignRoleDto
{
    public string UserId { get; set; }
    public List<string> RoleIds { get; set; }
}