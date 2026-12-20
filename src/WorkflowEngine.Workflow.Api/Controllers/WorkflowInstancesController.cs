using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions.Services;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Application.UseCases.Instances;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("api/v1/instances")]
public sealed class WorkflowInstancesController(IWorkflowInstanceService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkflowInstanceResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowInstanceResponse>>> GetAll(
        [FromQuery] int? profileId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(
            new GetWorkflowInstancesQuery(profileId, status),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<WorkflowInstanceResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowInstanceResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType<WorkflowInstanceResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowInstanceResponse>> Start(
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

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPost("{id:guid}/advance")]
    [ProducesResponseType<WorkflowInstanceResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkflowInstanceResponse>> CompleteTask(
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

        return Ok(updated);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<WorkflowInstanceResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowInstanceResponse>> Update(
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

        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await service.DeleteAsync(new DeleteWorkflowInstanceCommand(id), cancellationToken);
        return NoContent();
    }
}
