using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions.Services;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Application.UseCases.Definitions;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/workflows")]
public sealed class WorkflowDefinitionsController(IWorkflowDefinitionService service) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowProfileResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowProfileResponse>>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(cancellationToken);
        return Success(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowProfileResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowProfileResponse>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        return Success(result);
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowProfileResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<WorkflowProfileResponse>>> Create(
        [FromBody] CreateWorkflowProfileRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateWorkflowProfileCommand(
            request.ProfileName,
            request.ProfileStatus,
            request.Actor ?? "system",
            MapSteps(request.Steps));

        var created = await service.CreateAsync(command, cancellationToken);
        return Created(created, "Workflow profile created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowProfileResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowProfileResponse>>> Update(
        int id,
        [FromBody] UpdateWorkflowProfileRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateWorkflowProfileCommand(
            id,
            request.ProfileName,
            request.ProfileStatus,
            request.Actor ?? "system",
            MapSteps(request.Steps));

        var updated = await service.UpdateAsync(command, cancellationToken);
        return Success(updated, "Workflow profile updated");
    }

    [HttpPost("{id:int}/publish")]
    [ProducesResponseType<ApiResponse<WorkflowProfileResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowProfileResponse>>> Publish(
        int id,
        CancellationToken cancellationToken)
    {
        var published = await service.PublishAsync(new PublishWorkflowProfileCommand(id, "system"), cancellationToken);
        return Success(published, "Workflow profile published");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await service.DeleteAsync(new DeleteWorkflowProfileCommand(id), cancellationToken);
        return NoContentResponse();
    }

    private static IReadOnlyList<StepInput> MapSteps(IReadOnlyList<StepRequest> steps) =>
        steps.Select(s => new StepInput(
            s.Seq,
            s.Name,
            s.Type,
            s.Handler,
            s.Expire,
            s.TaskTitleTmpl,
            s.TaskDescTmpl,
            s.IsParallel,
            s.ParallelGroupId,
            s.Roles?.Select(r => new RoleInput(r.RoleType, r.RoleName, r.RoleHandler)).ToList(),
            s.Rules?.Select(ru => new StepRuleInput(ru.Label, ru.Status, ru.Wta, ru.ToStepSeq)).ToList()
        )).ToList();
}
