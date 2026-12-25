using Microsoft.AspNetCore.Mvc;
using Nexora.Api.RequestModel;
using NEXORA.Application.Dto.Employee;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace Nexora.Api.Controllers;

[Route("api/employee")]
public class EmployeeController(IEmployeeService service):ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        try
        {
            var employees = await service.GetEmployees();
            return Ok(employees);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(string id)
    {
        try
        {
            var employee= await service.GetEmployeeById(id);
            return Ok(employee);

        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
            
        }
        
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromForm] EmployeeCreateRequestModel model)
    {
        try
        {
            var employeeDto = new EmployeeCreateDto
            {
                FullName = model.FullName,
                EmployeeCode = model.EmployeeCode,
                WorkEmail = model.WorkEmail,
                PersonalEmail = model.PersonalEmail,
                Gender = model.Gender!,
                DepartmentId = model.DepartmentId,
                DOB = model.DOB,
                JoiningDate = model.JoiningDate,
                Photo = model.Photo
            };

            await service.CreateEmployee(employeeDto);

            return Ok(new
            {
                success = true,
                message = "Employee created successfully."
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }
    
}