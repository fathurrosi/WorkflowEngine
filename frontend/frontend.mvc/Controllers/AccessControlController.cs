using frontend.mvc.Models;
using frontend.mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace frontend.mvc.Controllers;

public class AccessControlController(UserManagementApiClient userManagementApi) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            ViewBag.Applications = await userManagementApi.GetApplicationsAsync();
            ViewBag.Roles = await userManagementApi.GetRolesAsync();
            ViewBag.Menus = await userManagementApi.GetMenusAsync();
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Cannot load access control data: {ex.Message}";
            ViewBag.Applications = new List<ApplicationVm>();
            ViewBag.Roles = new List<RoleVm>();
            ViewBag.Menus = new List<MenuVm>();
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateApplication(ApplicationVm model)
    {
        try
        {
            await userManagementApi.CreateApplicationAsync(model);
            TempData["Success"] = $"Application '{model.ApplicationName}' created.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> CreateRole(RoleVm model)
    {
        try
        {
            await userManagementApi.CreateRoleAsync(model);
            TempData["Success"] = $"Role '{model.RoleName}' created.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}

