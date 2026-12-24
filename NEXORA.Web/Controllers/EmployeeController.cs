using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NEXORA.Controllers;
[Authorize]
[Route("/employee")]
public class EmployeeController:Controller
{
    public ViewResult Create()
    {
        return View();
    }
    
}