using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("api/v1/workflow-step-rules")]
public sealed class WorkflowStepRulesController(
    IGenericRepository<WorkflowStepRule> repository,
    IMapper mapper,
    IDateTimeProvider clock) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkflowStepRuleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowStepRuleDto>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Ok(mapper.Map<List<WorkflowStepRuleDto>>(items));
    }

    [HttpGet("by-step/{stepId:int}")]
    [ProducesResponseType<IReadOnlyList<WorkflowStepRuleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowStepRuleDto>>> GetByStep(int stepId)
    {
        var items = await repository.GetListAsync(x => x.StepId == stepId);
        return Ok(mapper.Map<List<WorkflowStepRuleDto>>(items));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<WorkflowStepRuleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowStepRuleDto>> GetById(int id)
    {
        var entity = await repository.FindNoTracking(x => x.StepRuleId == id);
        return entity is null ? NotFound() : Ok(mapper.Map<WorkflowStepRuleDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<WorkflowStepRuleDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<WorkflowStepRuleDto>> Create([FromBody] WorkflowStepRuleDto dto)
    {
        var entity = mapper.Map<WorkflowStepRule>(dto);
        entity.StepRuleId = 0;
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.StepRuleId }, mapper.Map<WorkflowStepRuleDto>(created));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<WorkflowStepRuleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowStepRuleDto>> Update(int id, [FromBody] WorkflowStepRuleDto dto)
    {
        var existing = await repository.Find(x => x.StepRuleId == id);
        if (existing is null) return NotFound();

        existing.StepId = dto.StepId;
        existing.StepRuleLabel = dto.StepRuleLabel;
        existing.StepRuleStatus = dto.StepRuleStatus;
        existing.StepRuleWta = dto.StepRuleWta;
        existing.StepRuleToStepId = dto.StepRuleToStepId;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Ok(mapper.Map<WorkflowStepRuleDto>(updated));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repository.Find(x => x.StepRuleId == id);
        if (existing is null) return NotFound();

        await repository.Remove(existing);
        return NoContent();
    }
}

