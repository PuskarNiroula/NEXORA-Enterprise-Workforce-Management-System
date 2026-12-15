using NEXORA.Domain.Enums;

namespace NEXORA.Domain.Entities;

public class Position
{
    public int PositionId { get; set; }
    public string Name { get; set; }=string.Empty;
    public string? Description { get; set; }=string.Empty;
    public string  Status { get; set; }=string.Empty;
}