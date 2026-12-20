using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Contracts;

namespace WorkflowEngine.Workflow.Api.Common;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected ActionResult<ApiResponse<T>> Success<T>(T data, string message = "Success") =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse<T>> Created<T>(T data, string message = "Created") =>
        StatusCode(StatusCodes.Status201Created, ApiResponse<T>.Ok(data, message));

    protected ActionResult BadRequestResponse(string message) =>
        BadRequest(ApiResponse<object>.Fail(message));

    protected ActionResult NotFoundResponse(string message = "Data not found") =>
        NotFound(ApiResponse<object>.Fail(message));

    protected IActionResult NoContentResponse() =>
        NoContent();
}
