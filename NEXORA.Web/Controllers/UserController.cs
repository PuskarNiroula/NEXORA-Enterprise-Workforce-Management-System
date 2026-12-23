using Microsoft.AspNetCore.Mvc;

namespace NEXORA.Controllers;
[Route("/users")]
public class UserController:Controller
{

    public ViewResult Index()
    {
        return View();
    }

    [HttpGet("assign-role/{id}")]
    public ViewResult AssignRole(string id)
    {
        return View();
    }
    
    
    
}