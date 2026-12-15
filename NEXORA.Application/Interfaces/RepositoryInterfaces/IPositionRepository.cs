using NEXORA.Application.Dto.Position;
using NEXORA.Domain.Entities;

namespace NEXORA.Application.Interfaces.RepositoryInterfaces;

public interface IPositionRepository
{
    public Task<Position> GetPositionById(int positionId);
    public Task<Position?> GetPositionByName(string name, int? positionId = null);
    public Task<List<Position>> GetAllPositions();
    public Task CreatePosition(PositionCreateDto dto);
    public Task<List<Position>> GetAllActivePositions();
    public Task UpdatePosition(PositionUpdateDto dto);
    public Task ActivatePosition(int positionId);
    public Task DeactivatePosition(int positionId);
}