using Microsoft.EntityFrameworkCore;
using NEXORA.Application.Dto.Position;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Domain.Entities;
using NEXORA.Domain.Enums;
using NEXORA.Infrastructure.Data;

namespace NEXORA.Infrastructure.Repository;

public class PositionRepository(ApplicationDbContext context):IPositionRepository
{
    public async Task<Position> GetPositionById(int positionId)
    {
        return await context.Positions.FindAsync(positionId)??throw new KeyNotFoundException("Position not found");
    }

    public Task<Position?> GetPositionByName(string name, int? positionId = null)
    {
        var query = context.Positions.AsNoTracking();
        
        if (positionId != null)
        {
            query = query.Where(x=>x.PositionId != positionId);
        }

        query = query.Where(x => x.Name == name);
        return query.FirstOrDefaultAsync();

    }

   

    public async Task<List<Position>> GetAllPositions()
    {
        return await context.Positions.ToListAsync();

    }

    public async Task CreatePosition(PositionCreateDto dto)
    {
        var position = new Position()
        {
            Name = dto.Name,
            Description = dto.Description,
            Status = PositionStatusEnum.Active,

        };
            context.Positions.Add(position);
            await context.SaveChangesAsync();
    }

    public Task<List<Position>> GetAllActivePositions()
    {
       return context.Positions
           .Where(p => p.Status == PositionStatusEnum.Active)
           .ToListAsync();
    }

    public async Task UpdatePosition(PositionUpdateDto dto)
    {
        var position = await context.Positions.FindAsync(dto.PositionId);
        if(position == null)
            throw new KeyNotFoundException("Position not found");
        position.Name = dto.Name;
        position.Description = dto.Description;
        await context.SaveChangesAsync();
        
    }

    public async Task ActivatePosition(int positionId)
    {
        //trying to catch the DbUpdateConcurrencyException for test Case
        var position = new Position()
        {
            Status = PositionStatusEnum.Active,
            PositionId = positionId,
        };
        context.Positions.Update(position);
        await context.SaveChangesAsync();
    }

    public async Task DeactivatePosition(int positionId)
    {
        //trying to catch the DbUpdateConcurrencyException for test Case
        var position = new Position()
        {
            Status = PositionStatusEnum.Inactive,
            PositionId = positionId,
        };
        context.Positions.Update(position);
        await context.SaveChangesAsync();
    }
}