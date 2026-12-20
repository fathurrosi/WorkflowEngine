using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/workflow-steps")]
public sealed class WorkflowStepsController(
    IGenericRepository<WorkflowStep> repository,
    IMapper mapper,
    IDateTimeProvider clock) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowStepDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowStepDto>>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Success<IReadOnlyList<WorkflowStepDto>>(mapper.Map<List<WorkflowStepDto>>(items));
    }

    [HttpGet("by-profile/{profileId:int}")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowStepDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowStepDto>>>> GetByProfile(int profileId)
    {
        var items = await repository.GetListAsync(x => x.ProfileId == profileId);
        return Success<IReadOnlyList<WorkflowStepDto>>(mapper.Map<List<WorkflowStepDto>>(items.OrderBy(x => x.StepSeq).ToList()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowStepDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowStepDto>>> GetById(int id)
    {
        var entity = await repository.FindNoTracking(x => x.StepId == id);
        return entity is null
            ? NotFoundResponse($"Workflow step '{id}' not found.")
            : Success(mapper.Map<WorkflowStepDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowStepDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<WorkflowStepDto>>> Create([FromBody] WorkflowStepDto dto)
    {
        var entity = mapper.Map<WorkflowStep>(dto);
        entity.StepId = 0;
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return Created(mapper.Map<WorkflowStepDto>(created), "Workflow step created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowStepDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowStepDto>>> Update(int id, [FromBody] WorkflowStepDto dto)
    {
        var existing = await repository.Find(x => x.StepId == id);
        if (existing is null) return NotFoundResponse($"Workflow step '{id}' not found.");

        existing.ProfileId = dto.ProfileId;
        existing.StepSeq = dto.StepSeq;
        existing.StepName = dto.StepName;
        existing.StepType = dto.StepType;
        existing.StepHandler = dto.StepHandler;
        existing.StepExpire = dto.StepExpire;
        existing.StepTaskTitleTmpl = dto.StepTaskTitleTmpl;
        existing.StepTaskDescTmpl = dto.StepTaskDescTmpl;
        existing.StepOnTaskCreatedHandler = dto.StepOnTaskCreatedHandler;
        existing.StepOnTaskCompletedHandler = dto.StepOnTaskCompletedHandler;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Success(mapper.Map<WorkflowStepDto>(updated), "Workflow step updated");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repository.Find(x => x.StepId == id);
        if (existing is null) return NotFoundResponse($"Workflow step '{id}' not found.");

        await repository.Remove(existing);
        return NoContentResponse();
    }
}
