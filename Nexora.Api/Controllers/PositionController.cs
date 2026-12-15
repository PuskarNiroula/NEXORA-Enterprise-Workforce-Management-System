using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexora.Api.ViewModel.Position;
using NEXORA.Application.Dto.Position;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace Nexora.Api.Controllers;
[Authorize]
[ApiController]
[Route("api/position/")]
public class PositionController(IPositionService service):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Index() {
        try {
            var positions = await service.GetAllPositions();
            var response = positions.Select(p => new PositionViewModel()
            {
                Name = p.Name,
                PositionId = p.PositionId,
                Status = p.Status,
                Description = p.Description,
            }).ToList();
            return Ok(response);

        }catch (Exception e) {
            return BadRequest(e.Message);
        }
        
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(PositionCreateDto dto)
    {
        try
        {
            await service.CreatePosition(dto);
            return Ok("Position created");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
        
    }

    [HttpPut("{positionId}/update")]
    public async Task<IActionResult> Update(int positionId, PositionUpdateDto dto) {
        try {
            if(positionId < 1 ||dto.PositionId != positionId )
                throw new Exception("Invalid position id");
            await service.UpdatePosition(dto);
            return Ok("Position updated");

        }catch (Exception e) {
            return BadRequest(e.Message);
        }
    }

    [HttpPatch("{id}/activate")]
    public async Task<IActionResult> ActivatePosition(int id)
    {
        try {
            if(id<1) throw new Exception("Invalid position id");
            await  service.ActivatePosition(id);
            return Ok("Position activated");
        }catch (Exception e) {
            return BadRequest(e.Message);
        }
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> DeactivatePosition(int id) {

        try
        {
            if (id < 1) throw new Exception("Invalid position id");
            await service.DeactivatePosition(id);
            return Ok("Position deactivated");

        }
        catch (Exception e) {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("{id}/get")]
    public async Task<IActionResult> GetPositionById(int id)
    {
        try
        {
            if (id < 1) throw new Exception("Invalid position id");
            var position = await service.GetPositionById(id);
            return Ok(position);

        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    
    
    
    
}