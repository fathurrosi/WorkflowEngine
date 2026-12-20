using Microsoft.AspNetCore.Mvc;
using UserManagement.Api.Common;

namespace UserManagement.Api.Controllers;

[Route("health")]
public sealed class HealthController : BaseApiController
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        service = "UserManagement.Api",
        status = "Healthy",
        timestampUtc = DateTime.UtcNow
    });
}

