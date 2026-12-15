using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NEXORA.Controllers;
[Authorize]
[Route("/designations/")]

public class PositionController:Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpGet("edit/{positionId}")]
    public IActionResult Edit(int positionId)
    {
        return View();
    }
}