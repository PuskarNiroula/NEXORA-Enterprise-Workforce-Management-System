namespace Nexora.Api.ViewModel.Team;

public class TeamViewModel
{
    public int TeamId { get; set; }
    public string TeamName { get; set; }=string.Empty;
    public string DepartmentName { get; set; }=string.Empty;
    public string Status { get; set; }=string.Empty;
    
    public Guid? DepartmentId { get; set; }
}