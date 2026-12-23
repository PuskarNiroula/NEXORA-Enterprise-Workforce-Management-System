namespace Nexora.Api.RequestModel;

public class RoleAssignRequestModel
{
    
    public string UserId { get; set; }=String.Empty;
    public List<String> RoleIds { get; set; } = [];

}