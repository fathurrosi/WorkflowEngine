using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("api/v1/workflow-steps")]
public sealed class WorkflowStepsController(
    IGenericRepository<WorkflowStep> repository,
    IMapper mapper,
    IDateTimeProvider clock) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkflowStepDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowStepDto>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Ok(mapper.Map<List<WorkflowStepDto>>(items));
    }

    [HttpGet("by-profile/{profileId:int}")]
    [ProducesResponseType<IReadOnlyList<WorkflowStepDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowStepDto>>> GetByProfile(int profileId)
    {
        var items = await repository.GetListAsync(x => x.ProfileId == profileId);
        return Ok(mapper.Map<List<WorkflowStepDto>>(items.OrderBy(x => x.StepSeq).ToList()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<WorkflowStepDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowStepDto>> GetById(int id)
    {
        var entity = await repository.FindNoTracking(x => x.StepId == id);
        return entity is null ? NotFound() : Ok(mapper.Map<WorkflowStepDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<WorkflowStepDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<WorkflowStepDto>> Create([FromBody] WorkflowStepDto dto)
    {
        var entity = mapper.Map<WorkflowStep>(dto);
        entity.StepId = 0;
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.StepId }, mapper.Map<WorkflowStepDto>(created));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<WorkflowStepDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowStepDto>> Update(int id, [FromBody] WorkflowStepDto dto)
    {
        var existing = await repository.Find(x => x.StepId == id);
        if (existing is null) return NotFound();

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
        return Ok(mapper.Map<WorkflowStepDto>(updated));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repository.Find(x => x.StepId == id);
        if (existing is null) return NotFound();

        await repository.Remove(existing);
        return NoContent();
    }
}

