using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions.Services;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Application.UseCases.Instances;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/instances")]
public sealed class WorkflowInstancesController(IWorkflowInstanceService service) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowInstanceResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowInstanceResponse>>>> GetAll(
        [FromQuery] int? profileId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(
            new GetWorkflowInstancesQuery(profileId, status),
            cancellationToken);
        return Success(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ApiResponse<WorkflowInstanceResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowInstanceResponse>>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        return Success(result);
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowInstanceResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowInstanceResponse>>> Start(
        [FromBody] StartWorkflowInstanceRequest request,
        CancellationToken cancellationToken)
    {
        var created = await service.StartAsync(
            new StartWorkflowInstanceCommand(
                request.ProfileId,
                request.RefObject,
                request.RefId,
                request.Actor ?? "system"),
            cancellationToken);

        return Created(created, "Workflow instance started");
    }

    [HttpPost("{id:guid}/advance")]
    [ProducesResponseType<ApiResponse<WorkflowInstanceResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<WorkflowInstanceResponse>>> CompleteTask(
        Guid id,
        [FromBody] CompleteWorkflowTaskRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await service.CompleteTaskAsync(
            new CompleteWorkflowTaskCommand(
                id,
                request.TaskId,
                request.RuleId,
                request.Outcome,
                request.Actor ?? "system",
                request.Comment),
            cancellationToken);

        return Success(updated, "Workflow task completed");
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<ApiResponse<WorkflowInstanceResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowInstanceResponse>>> Update(
        Guid id,
        [FromBody] UpdateWorkflowInstanceRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await service.UpdateAsync(
            new UpdateWorkflowInstanceCommand(
                id,
                request.Status,
                request.RefObject,
                request.RefId,
                request.Actor ?? "system"),
            cancellationToken);

        return Success(updated, "Workflow instance updated");
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await service.DeleteAsync(new DeleteWorkflowInstanceCommand(id), cancellationToken);
        return NoContentResponse();
    }
}
