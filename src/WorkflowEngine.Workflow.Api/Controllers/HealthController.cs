using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("health")]
public sealed class HealthController : BaseApiController
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        service = "WorkflowEngine.Workflow.Api",
        status = "Healthy",
        timestampUtc = DateTime.UtcNow
    });
}
