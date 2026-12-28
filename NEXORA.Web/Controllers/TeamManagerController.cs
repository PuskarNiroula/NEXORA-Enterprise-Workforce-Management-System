using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NEXORA.Controllers;

[Authorize]
[Route("team/manage")]
public class TeamManagerController : Controller
{
    [HttpGet("{teamId:int}")]
    public IActionResult Index(int teamId)
    {
        if (teamId < 1)
            return BadRequest();

        ViewData["TeamId"] = teamId;
        return View("~/Views/TeamManager/Manage.cshtml");
    }
}
