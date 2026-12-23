namespace NEXORA.Application.Dto.Role;

public class PermissionCreateDto
{
    public string Name { get; set; } =string.Empty;
    public string? Description { get; set; }
    public string Module { get; set; }=string.Empty;
}