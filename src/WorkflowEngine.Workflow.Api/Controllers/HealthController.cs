using Microsoft.AspNetCore.Mvc;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        service = "WorkflowEngine.Workflow.Api",
        status = "Healthy",
        timestampUtc = DateTime.UtcNow
    });
}

