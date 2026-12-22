
namespace NEXORA.Domain.Entities;

public class Role
{
    public string Id { get; set; }=string.Empty;
    public string? Name { get; set; }=string.Empty;
    public string? NormalizedName { get; set; }=string.Empty;
    public string ConcurrencyStamp { get; set; }=string.Empty;
    public string? Description { get; set; }
    
    public bool IsActive { get; set; }
    public bool IsDefault { get; set; }
    
}