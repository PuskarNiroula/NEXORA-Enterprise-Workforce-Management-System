using NEXORA.Application.Dto.Position;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace NEXORA.Application.Services;

public class PositionService(IPositionRepository repository):IPositionService
{
    public async Task<PositionDto> GetPositionById(int positionId)
    {
        var position= await repository.GetPositionById(positionId);

        return new PositionDto()
        {
            PositionId = position.PositionId,
            Name = position.Name,
            Description = position.Description,
            Status = position.Status,
        };

    }

    public async Task<List<PositionDto>> GetAllPositions()
    {
        var positions= await repository.GetAllPositions();
        return positions.Select(p => new PositionDto()
        {
            Name = p.Name,
            PositionId = p.PositionId,
            Status = p.Status,
            Description = p.Description,
        }).ToList();


    }

    public async Task<List<PositionDto>> GetAllActivePositions(string name)
    {
        var activePositions = await repository.GetAllActivePositions();
        return activePositions.Select(s => new PositionDto()
        {
            Name = s.Name,
            PositionId = s.PositionId,
            Status = s.Status,
            Description = s.Description,
            
        }).ToList();
    }

    public async Task CreatePosition(PositionCreateDto dto)
    {
        await ValidatePosition(dto.Name);
        await repository.CreatePosition(dto);
    }

    public async Task UpdatePosition(PositionUpdateDto dto)
    {
        await ValidatePosition(dto.Name,dto.PositionId);
        await repository.UpdatePosition(dto);
        
    }

    public async Task ActivatePosition(int positionId)
    {
        await repository.ActivatePosition(positionId);
      
    }

    public async Task DeactivatePosition(int positionId)
    {
        await repository.DeactivatePosition(positionId);
    }

    private async Task ValidatePosition(string name,int? positionId=null)
    {
        if(name.Trim()=="") throw new ArgumentException("Position name cannot be empty");
        
        var position = await repository.GetPositionByName(name, positionId);
        if(position!=null)
            throw new System.Exception("Position with name " + name + " already exists");
        
    }
    
}