using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("api/v1/workflow-tasks")]
public sealed class WorkflowTasksController(
    IGenericRepository<WorkflowTask> repository,
    IMapper mapper,
    IDateTimeProvider clock) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkflowTaskDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowTaskDto>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Ok(mapper.Map<List<WorkflowTaskDto>>(items));
    }

    [HttpGet("by-instance/{instanceId:guid}")]
    [ProducesResponseType<IReadOnlyList<WorkflowTaskDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowTaskDto>>> GetByInstance(Guid instanceId)
    {
        var items = await repository.GetListAsync(x => x.InstanceId == instanceId);
        return Ok(mapper.Map<List<WorkflowTaskDto>>(items));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<WorkflowTaskDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowTaskDto>> GetById(Guid id)
    {
        var entity = await repository.FindNoTracking(x => x.TaskId == id);
        return entity is null ? NotFound() : Ok(mapper.Map<WorkflowTaskDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<WorkflowTaskDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<WorkflowTaskDto>> Create([FromBody] WorkflowTaskDto dto)
    {
        var entity = mapper.Map<WorkflowTask>(dto);
        if (entity.TaskId == Guid.Empty) entity.TaskId = Guid.NewGuid();
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.TaskId }, mapper.Map<WorkflowTaskDto>(created));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<WorkflowTaskDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowTaskDto>> Update(Guid id, [FromBody] WorkflowTaskDto dto)
    {
        var existing = await repository.Find(x => x.TaskId == id);
        if (existing is null) return NotFound();

        existing.InstanceId = dto.InstanceId;
        existing.TaskTitle = dto.TaskTitle;
        existing.TaskDesc = dto.TaskDesc;
        existing.TaskStartDate = dto.TaskStartDate;
        existing.TaskDueDate = dto.TaskDueDate;
        existing.TaskUserControl = dto.TaskUserControl;
        existing.TaskRefObject = dto.TaskRefObject;
        existing.TaskRefId = dto.TaskRefId;
        existing.ExecutorId = dto.ExecutorId;
        existing.ExecutorName = dto.ExecutorName;
        existing.ExecutorPositionId = dto.ExecutorPositionId;
        existing.ExecutorPositionTitle = dto.ExecutorPositionTitle;
        existing.ExecutorUnitId = dto.ExecutorUnitId;
        existing.ExecutorUnitName = dto.ExecutorUnitName;
        existing.ExecutorComment = dto.ExecutorComment;
        existing.TaskAlertId = dto.TaskAlertId;
        existing.TaskStatus = dto.TaskStatus;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Ok(mapper.Map<WorkflowTaskDto>(updated));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await repository.Find(x => x.TaskId == id);
        if (existing is null) return NotFound();

        await repository.Remove(existing);
        return NoContent();
    }
}

