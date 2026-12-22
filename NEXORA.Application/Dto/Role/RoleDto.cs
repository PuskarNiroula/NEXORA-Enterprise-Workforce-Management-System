namespace NEXORA.Application.Dto.Role;

public class RoleDto
{
    public string Id { get; set; }=string.Empty;
    public string? Name { get; set; }
    public string? NormalizedName { get; set; }
    public string? Description { get; set; }
    
    public bool IsActive { get; set; }
     public bool IsDefault { get; set; }
}