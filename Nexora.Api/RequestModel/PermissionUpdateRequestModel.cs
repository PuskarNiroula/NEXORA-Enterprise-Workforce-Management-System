namespace Nexora.Api.RequestModel;

public class PermissionUpdateRequestModel
{
    public string RoleId { get; set; }=string.Empty;
    public List<string> Permissions { get; set; } = [];
}