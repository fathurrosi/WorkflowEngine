using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("api/v1/workflow-task-assignees")]
public sealed class WorkflowTaskAssigneesController(
    IGenericRepository<WorkflowTaskAssignee> repository,
    IMapper mapper,
    IDateTimeProvider clock) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkflowTaskAssigneeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowTaskAssigneeDto>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Ok(mapper.Map<List<WorkflowTaskAssigneeDto>>(items));
    }

    [HttpGet("by-task/{taskId:guid}")]
    [ProducesResponseType<IReadOnlyList<WorkflowTaskAssigneeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowTaskAssigneeDto>>> GetByTask(Guid taskId)
    {
        var items = await repository.GetListAsync(x => x.TaskId == taskId);
        return Ok(mapper.Map<List<WorkflowTaskAssigneeDto>>(items.OrderBy(x => x.AssigneeSeq).ToList()));
    }

    [HttpGet("{taskId:guid}/{seq:int}")]
    [ProducesResponseType<WorkflowTaskAssigneeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowTaskAssigneeDto>> GetById(Guid taskId, int seq)
    {
        var entity = await repository.FindNoTracking(x => x.TaskId == taskId && x.AssigneeSeq == seq);
        return entity is null ? NotFound() : Ok(mapper.Map<WorkflowTaskAssigneeDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<WorkflowTaskAssigneeDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<WorkflowTaskAssigneeDto>> Create([FromBody] WorkflowTaskAssigneeDto dto)
    {
        var entity = mapper.Map<WorkflowTaskAssignee>(dto);
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return CreatedAtAction(
            nameof(GetById),
            new { taskId = created.TaskId, seq = created.AssigneeSeq },
            mapper.Map<WorkflowTaskAssigneeDto>(created));
    }

    [HttpPut("{taskId:guid}/{seq:int}")]
    [ProducesResponseType<WorkflowTaskAssigneeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowTaskAssigneeDto>> Update(
        Guid taskId,
        int seq,
        [FromBody] WorkflowTaskAssigneeDto dto)
    {
        var existing = await repository.Find(x => x.TaskId == taskId && x.AssigneeSeq == seq);
        if (existing is null) return NotFound();

        existing.TaskAssigneeType = dto.TaskAssigneeType;
        existing.TaskAssigneeValue = dto.TaskAssigneeValue;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Ok(mapper.Map<WorkflowTaskAssigneeDto>(updated));
    }

    [HttpDelete("{taskId:guid}/{seq:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid taskId, int seq)
    {
        var existing = await repository.Find(x => x.TaskId == taskId && x.AssigneeSeq == seq);
        if (existing is null) return NotFound();

        await repository.Remove(existing);
        return NoContent();
    }
}

