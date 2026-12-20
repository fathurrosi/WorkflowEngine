using frontend.mvc.Models;
using frontend.mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace frontend.mvc.Controllers;

public class UsersController(UserManagementApiClient userManagementApi) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var users = await userManagementApi.GetUsersAsync();
            return View(users);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Cannot load users: {ex.Message}";
            return View(new List<UserVm>());
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserVm model)
    {
        try
        {
            await userManagementApi.CreateUserAsync(model);
            TempData["Success"] = $"User '{model.Username}' created.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(long id)
    {
        var user = await userManagementApi.GetUserByIdAsync(id);
        if (user is null) return NotFound();
        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(long id, UserVm model)
    {
        try
        {
            await userManagementApi.UpdateUserAsync(id, model);
            TempData["Success"] = $"User '{model.Username}' updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return View(model);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            await userManagementApi.DeleteUserAsync(id);
            TempData["Success"] = "User deleted.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}

