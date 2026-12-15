using NEXORA.Application.Dto.Position;

namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface IPositionService
{
    
    public Task<PositionDto> GetPositionById(int positionId);
    
    public Task<List<PositionDto>> GetAllPositions();
    
    public Task<List<PositionDto>> GetAllActivePositions(string name);
    
    public Task CreatePosition(PositionCreateDto dto);
    public Task UpdatePosition(PositionUpdateDto dto);
    public Task ActivatePosition(int positionId);
    public Task DeactivatePosition(int positionId);
    
}