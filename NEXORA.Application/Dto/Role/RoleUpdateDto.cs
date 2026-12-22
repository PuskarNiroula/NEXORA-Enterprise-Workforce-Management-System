namespace NEXORA.Application.Dto.Role;

public class RoleUpdateDto(string id,string name , string? description):RoleCreateDto(name,description)
{
    public string Id { get; set; } = id;
}