using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/workflow-task-assignees")]
public sealed class WorkflowTaskAssigneesController(
    IGenericRepository<WorkflowTaskAssignee> repository,
    IMapper mapper,
    IDateTimeProvider clock) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowTaskAssigneeDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowTaskAssigneeDto>>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Success<IReadOnlyList<WorkflowTaskAssigneeDto>>(mapper.Map<List<WorkflowTaskAssigneeDto>>(items));
    }

    [HttpGet("by-task/{taskId:guid}")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowTaskAssigneeDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowTaskAssigneeDto>>>> GetByTask(Guid taskId)
    {
        var items = await repository.GetListAsync(x => x.TaskId == taskId);
        return Success<IReadOnlyList<WorkflowTaskAssigneeDto>>(
            mapper.Map<List<WorkflowTaskAssigneeDto>>(items.OrderBy(x => x.AssigneeSeq).ToList()));
    }

    [HttpGet("{taskId:guid}/{seq:int}")]
    [ProducesResponseType<ApiResponse<WorkflowTaskAssigneeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowTaskAssigneeDto>>> GetById(Guid taskId, int seq)
    {
        var entity = await repository.FindNoTracking(x => x.TaskId == taskId && x.AssigneeSeq == seq);
        return entity is null
            ? NotFoundResponse($"Workflow task assignee '{taskId}/{seq}' not found.")
            : Success(mapper.Map<WorkflowTaskAssigneeDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowTaskAssigneeDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<WorkflowTaskAssigneeDto>>> Create([FromBody] WorkflowTaskAssigneeDto dto)
    {
        var entity = mapper.Map<WorkflowTaskAssignee>(dto);
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return Created(mapper.Map<WorkflowTaskAssigneeDto>(created), "Workflow task assignee created");
    }

    [HttpPut("{taskId:guid}/{seq:int}")]
    [ProducesResponseType<ApiResponse<WorkflowTaskAssigneeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowTaskAssigneeDto>>> Update(
        Guid taskId,
        int seq,
        [FromBody] WorkflowTaskAssigneeDto dto)
    {
        var existing = await repository.Find(x => x.TaskId == taskId && x.AssigneeSeq == seq);
        if (existing is null) return NotFoundResponse($"Workflow task assignee '{taskId}/{seq}' not found.");

        existing.TaskAssigneeType = dto.TaskAssigneeType;
        existing.TaskAssigneeValue = dto.TaskAssigneeValue;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Success(mapper.Map<WorkflowTaskAssigneeDto>(updated), "Workflow task assignee updated");
    }

    [HttpDelete("{taskId:guid}/{seq:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid taskId, int seq)
    {
        var existing = await repository.Find(x => x.TaskId == taskId && x.AssigneeSeq == seq);
        if (existing is null) return NotFoundResponse($"Workflow task assignee '{taskId}/{seq}' not found.");

        await repository.Remove(existing);
        return NoContentResponse();
    }
}
