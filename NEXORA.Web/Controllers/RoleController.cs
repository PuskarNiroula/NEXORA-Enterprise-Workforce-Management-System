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
}