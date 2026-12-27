using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NEXORA.Domain.Constants.Permissions;

namespace NEXORA.Controllers;
[Authorize]
public class DepartmentController:Controller
{
    [HttpGet]
    [HasPermission(DepartmentPermissions.View)]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    [HasPermission(DepartmentPermissions.Create)]
    public IActionResult Create()
    {
        return View();
    }

    [HttpGet]
    [HasPermission(DepartmentPermissions.Edit)]
    public IActionResult Edit(Guid departmentId)
    {
        return View();
    }
}