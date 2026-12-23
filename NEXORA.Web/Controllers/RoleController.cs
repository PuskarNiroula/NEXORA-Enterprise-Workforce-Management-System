using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NEXORA.Controllers;

[Authorize]
[Route("roles/")]
public class RoleController : Controller
{
    
    
    [Route("")]
    public IActionResult Index()
    {
        return View();
    }

    [Route("create")]
    public IActionResult Create()
    {
        return View();
    }
    [Route("edit/{id}")]
    public IActionResult Edit(string id)
    {
        return View();
    }

    [Route("permissions/{id}")]
    public IActionResult ManagePermission(string id)
    {
        return View();
    }
}