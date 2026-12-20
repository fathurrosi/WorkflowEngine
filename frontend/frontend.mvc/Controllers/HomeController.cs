using frontend.mvc.Models;
using frontend.mvc.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace frontend.mvc.Controllers;

public class HomeController(
    WorkflowApiClient workflowApi,
    UserManagementApiClient userManagementApi) : Controller
{
    public async Task<IActionResult> Index()
    {
        var wfHealthTask = workflowApi.IsHealthyAsync();
        var umHealthTask = userManagementApi.IsHealthyAsync();
        await Task.WhenAll(wfHealthTask, umHealthTask);

        var vm = new DashboardVm
        {
            WorkflowApiHealthy = wfHealthTask.Result,
            UserManagementApiHealthy = umHealthTask.Result
        };

        if (vm.WorkflowApiHealthy)
        {
            var profiles = await workflowApi.GetProfilesAsync();
            var instances = await workflowApi.GetInstancesAsync();
            vm.ProfileCount = profiles.Count;
            vm.InstanceCount = instances.Count;
            vm.RecentProfiles = profiles.Take(5).ToList();
            vm.RecentInstances = instances.Take(5).ToList();
        }

        if (vm.UserManagementApiHealthy)
        {
            var users = await userManagementApi.GetUsersAsync();
            var roles = await userManagementApi.GetRolesAsync();
            var apps = await userManagementApi.GetApplicationsAsync();
            vm.UserCount = users.Count;
            vm.RoleCount = roles.Count;
            vm.ApplicationCount = apps.Count;
        }

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
