using Microsoft.AspNetCore.Mvc;

namespace NEXORA.Controllers;
public class TeamController:Controller
{

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Create()
    {
        return View();
    }

    public IActionResult Edit()
    {
        return View();
        
    }
    
}