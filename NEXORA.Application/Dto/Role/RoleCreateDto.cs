namespace NEXORA.Application.Dto.Role;

public class RoleCreateDto(string name, string? description)
{
    public string Name { get; set; } = name;
    public string? Description { get; set; } = description;
    public string NormalizedName { get; set; } = name.ToUpper();
}