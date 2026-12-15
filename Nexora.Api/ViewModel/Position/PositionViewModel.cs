namespace Nexora.Api.ViewModel.Position;

public class PositionViewModel
{
    public string Name { get; set; }
    public int PositionId { get; set; }
    public string Status { get; set; }
    public string? Description { get; set; }=string.Empty;
}