using Microsoft.AspNetCore.Mvc;
using Workflow.Api.Common;

namespace Workflow.Api.Controllers;

[Route("health")]
public sealed class HealthController : BaseApiController
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        service = "Workflow.Api",
        status = "Healthy",
        timestampUtc = DateTime.UtcNow
    });
}
