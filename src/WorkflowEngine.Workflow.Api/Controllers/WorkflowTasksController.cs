using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/workflow-tasks")]
public sealed class WorkflowTasksController(
    IGenericRepository<WorkflowTask> repository,
    IMapper mapper,
    IDateTimeProvider clock) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowTaskDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowTaskDto>>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Success<IReadOnlyList<WorkflowTaskDto>>(mapper.Map<List<WorkflowTaskDto>>(items));
    }

    [HttpGet("by-instance/{instanceId:guid}")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowTaskDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowTaskDto>>>> GetByInstance(Guid instanceId)
    {
        var items = await repository.GetListAsync(x => x.InstanceId == instanceId);
        return Success<IReadOnlyList<WorkflowTaskDto>>(mapper.Map<List<WorkflowTaskDto>>(items));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ApiResponse<WorkflowTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowTaskDto>>> GetById(Guid id)
    {
        var entity = await repository.FindNoTracking(x => x.TaskId == id);
        return entity is null
            ? NotFoundResponse($"Workflow task '{id}' not found.")
            : Success(mapper.Map<WorkflowTaskDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowTaskDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<WorkflowTaskDto>>> Create([FromBody] WorkflowTaskDto dto)
    {
        var entity = mapper.Map<WorkflowTask>(dto);
        if (entity.TaskId == Guid.Empty) entity.TaskId = Guid.NewGuid();
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return Created(mapper.Map<WorkflowTaskDto>(created), "Workflow task created");
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<ApiResponse<WorkflowTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowTaskDto>>> Update(Guid id, [FromBody] WorkflowTaskDto dto)
    {
        var existing = await repository.Find(x => x.TaskId == id);
        if (existing is null) return NotFoundResponse($"Workflow task '{id}' not found.");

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
        return Success(mapper.Map<WorkflowTaskDto>(updated), "Workflow task updated");
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await repository.Find(x => x.TaskId == id);
        if (existing is null) return NotFoundResponse($"Workflow task '{id}' not found.");

        await repository.Remove(existing);
        return NoContentResponse();
    }
}
