namespace NEXORA.Application.Dto.Team;

public class TeamCreateDto
{
    public string Name { get; set; } = "";
    public Guid DepartmentId { get; set; }
}