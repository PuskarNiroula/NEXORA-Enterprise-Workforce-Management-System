using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NEXORA.Controllers;
[Authorize]
[Route("/employees")]
public class EmployeeController:Controller
{
    [HttpGet("create")]
    public ViewResult Create()
    {
        return View();
    }

    public ViewResult Index()
    {
        return View();
    }
    
}