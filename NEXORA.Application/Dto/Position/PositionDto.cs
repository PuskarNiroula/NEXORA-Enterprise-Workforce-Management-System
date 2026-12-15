namespace NEXORA.Application.Dto.Position;

public class PositionDto
{
    public int PositionId { get; set; }
    public string Name { get; set; }=string.Empty;
    public string Status { get; set; }=string.Empty;
    public string? Description { get; set; }=string.Empty;
    
}