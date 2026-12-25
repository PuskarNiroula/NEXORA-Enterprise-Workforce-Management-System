
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nexora.Api.Authorization;
using Nexora.Api.ViewModel.Department;
using NEXORA.Application.Dto.Department;
using NEXORA.Application.Interfaces.ServiceInterfaces;
using NEXORA.Domain.Constants.Permissions;

namespace Nexora.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/department")]
public class DepartmentController(IDepartmentService service) : ControllerBase
{
    [HttpGet]

    [HasPermission(DepartmentPermissions.View)]
    public async Task<IActionResult> GetAll()
    {
        var departments = await service.GetAllDepartmentsAsync();

        var vms = departments.Select(d => new DepartmentWithStatusViewModel
        {
            DepartmentId = d.DepartmentId,
            Name = d.Name,
            Status = d.Status
        }).ToList();

        return Ok(vms);
    } 
    [HttpGet("active")]

    [HasPermission(DepartmentPermissions.View)]
    public async Task<IActionResult> GetAllActive()
    {
        var departments = await service.GetAllActiveDepartmentsAsync();

        var vms = departments.Select(d => new DepartmentViewModel
        {
            DepartmentId = d.DepartmentId,
            Name = d.Name,
        }).ToList();

        return Ok(vms);
    }
    
    
    

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var department = await service.GetDepartmentByIdAsync(id);

        var vm = new DepartmentWithStatusViewModel
        {
            DepartmentId = department.DepartmentId,
            Name = department.Name,
            Status = department.Status
        };

        return Ok(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DepartmentCreateDto dto)
    {
        await service.CreateDepartmentAsync(dto);

        return Ok("Department created successfully");
    }

    [HttpPut("{id:guid}/update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] DepartmentUpdateDto dto)
    {
        if(dto.DepartmentId != id)
            return StatusCode(500,"Something went wrong");
        try
        {

            await service.UpdateDepartmentAsync(dto);

            return Ok("Department updated successfully");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
    {
        await service.ActivateDepartment(id);

        return Ok("Department activated successfully");
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        await service.DeactivateDepartment(id);

        return Ok("Department deactivated successfully");
    }
    
    
}
