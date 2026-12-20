using frontend.mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace frontend.mvc.Controllers;

public class WorkflowsController(WorkflowApiClient workflowApi) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var profiles = await workflowApi.GetProfilesAsync();
            var instances = await workflowApi.GetInstancesAsync();
            ViewBag.Instances = instances;
            return View(profiles);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Cannot load workflows: {ex.Message}";
            ViewBag.Instances = new List<Models.WorkflowInstanceVm>();
            return View(new List<Models.WorkflowProfileVm>());
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var profile = await workflowApi.GetProfileByIdAsync(id);
        if (profile is null) return NotFound();
        return View(profile);
    }

    [HttpPost]
    public async Task<IActionResult> CreateQuick(string profileName, string step1Name, string step1Role, string step2Name)
    {
        try
        {
            await workflowApi.CreateProfileAsync(new
            {
                profileName,
                profileStatus = "ACTIVE",
                actor = "mvc-ui",
                steps = new object[]
                {
                    new
                    {
                        seq = 1,
                        name = step1Name,
                        type = "APPROVAL",
                        expire = 3,
                        taskTitleTmpl = step1Name,
                        roles = string.IsNullOrWhiteSpace(step1Role)
                            ? Array.Empty<object>()
                            : new object[] { new { roleType = "ROLE", roleName = step1Role } },
                        rules = new object[]
                        {
                            new { label = "Approve", status = "APPROVED", wta = false, toStepSeq = 2 },
                            new { label = "Reject", status = "REJECTED", wta = false, toStepSeq = (int?)null }
                        }
                    },
                    new
                    {
                        seq = 2,
                        name = string.IsNullOrWhiteSpace(step2Name) ? "Completed" : step2Name,
                        type = "END",
                        expire = 0,
                        taskTitleTmpl = string.IsNullOrWhiteSpace(step2Name) ? "Completed" : step2Name,
                        roles = Array.Empty<object>(),
                        rules = Array.Empty<object>()
                    }
                }
            });
            TempData["Success"] = $"Workflow profile '{profileName}' created.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> StartInstance(int profileId, string refObject, string refId, string actor)
    {
        try
        {
            var created = await workflowApi.StartInstanceAsync(profileId, refObject, refId, actor);
            TempData["Success"] = $"Instance started: {created?.Id}";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Advance(Guid instanceId, Guid? taskId, int? ruleId, string? outcome, string actor, string? comment)
    {
        try
        {
            await workflowApi.AdvanceInstanceAsync(instanceId, taskId, ruleId, outcome, actor, comment);
            TempData["Success"] = "Workflow task processed.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(InstanceDetails), new { id = instanceId });
    }

    public async Task<IActionResult> InstanceDetails(Guid id)
    {
        var instance = await workflowApi.GetInstanceByIdAsync(id);
        if (instance is null) return NotFound();
        var profile = await workflowApi.GetProfileByIdAsync(instance.ProfileId);
        ViewBag.Profile = profile;
        return View(instance);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProfile(int id)
    {
        try
        {
            await workflowApi.DeleteProfileAsync(id);
            TempData["Success"] = "Workflow profile deleted.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteInstance(Guid id)
    {
        try
        {
            await workflowApi.DeleteInstanceAsync(id);
            TempData["Success"] = "Workflow instance deleted.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}

