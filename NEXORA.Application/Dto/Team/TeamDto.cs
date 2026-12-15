
namespace NEXORA.Application.Dto.Team;

public class TeamDto(int teamId,string teamName, string departmentName, string status)
{
    public int TeamId { get; set; }=teamId;
    public string TeamName { get; set; } = teamName;
    public string DepartmentName { get; set; } = departmentName;
    public string Status { get; set; } = status;
    public Guid? DepartmentId { get; set; }=new Guid();
}