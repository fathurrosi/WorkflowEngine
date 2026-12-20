using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/workflow-step-rules")]
public sealed class WorkflowStepRulesController(
    IGenericRepository<WorkflowStepRule> repository,
    IMapper mapper,
    IDateTimeProvider clock) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowStepRuleDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowStepRuleDto>>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Success<IReadOnlyList<WorkflowStepRuleDto>>(mapper.Map<List<WorkflowStepRuleDto>>(items));
    }

    [HttpGet("by-step/{stepId:int}")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowStepRuleDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowStepRuleDto>>>> GetByStep(int stepId)
    {
        var items = await repository.GetListAsync(x => x.StepId == stepId);
        return Success<IReadOnlyList<WorkflowStepRuleDto>>(mapper.Map<List<WorkflowStepRuleDto>>(items));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowStepRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowStepRuleDto>>> GetById(int id)
    {
        var entity = await repository.FindNoTracking(x => x.StepRuleId == id);
        return entity is null
            ? NotFoundResponse($"Workflow step rule '{id}' not found.")
            : Success(mapper.Map<WorkflowStepRuleDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowStepRuleDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<WorkflowStepRuleDto>>> Create([FromBody] WorkflowStepRuleDto dto)
    {
        var entity = mapper.Map<WorkflowStepRule>(dto);
        entity.StepRuleId = 0;
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return Created(mapper.Map<WorkflowStepRuleDto>(created), "Workflow step rule created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowStepRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowStepRuleDto>>> Update(int id, [FromBody] WorkflowStepRuleDto dto)
    {
        var existing = await repository.Find(x => x.StepRuleId == id);
        if (existing is null) return NotFoundResponse($"Workflow step rule '{id}' not found.");

        existing.StepId = dto.StepId;
        existing.StepRuleLabel = dto.StepRuleLabel;
        existing.StepRuleStatus = dto.StepRuleStatus;
        existing.StepRuleWta = dto.StepRuleWta;
        existing.StepRuleToStepId = dto.StepRuleToStepId;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Success(mapper.Map<WorkflowStepRuleDto>(updated), "Workflow step rule updated");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repository.Find(x => x.StepRuleId == id);
        if (existing is null) return NotFoundResponse($"Workflow step rule '{id}' not found.");

        await repository.Remove(existing);
        return NoContentResponse();
    }
}
