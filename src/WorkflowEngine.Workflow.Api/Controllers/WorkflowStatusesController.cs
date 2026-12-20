using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/workflow-statuses")]
public sealed class WorkflowStatusesController(
    IGenericRepository<WorkflowStatus> repository,
    IMapper mapper,
    IDateTimeProvider clock) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowStatusDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowStatusDto>>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Success<IReadOnlyList<WorkflowStatusDto>>(mapper.Map<List<WorkflowStatusDto>>(items));
    }

    [HttpGet("{code}/{header}")]
    [ProducesResponseType<ApiResponse<WorkflowStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowStatusDto>>> GetById(string code, string header)
    {
        var entity = await repository.FindNoTracking(x => x.Code == code && x.Header == header);
        return entity is null
            ? NotFoundResponse($"Workflow status '{code}/{header}' not found.")
            : Success(mapper.Map<WorkflowStatusDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowStatusDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<WorkflowStatusDto>>> Create([FromBody] WorkflowStatusDto dto)
    {
        var entity = mapper.Map<WorkflowStatus>(dto);
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return Created(mapper.Map<WorkflowStatusDto>(created), "Workflow status created");
    }

    [HttpPut("{code}/{header}")]
    [ProducesResponseType<ApiResponse<WorkflowStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowStatusDto>>> Update(
        string code,
        string header,
        [FromBody] WorkflowStatusDto dto)
    {
        var existing = await repository.Find(x => x.Code == code && x.Header == header);
        if (existing is null) return NotFoundResponse($"Workflow status '{code}/{header}' not found.");

        existing.Name = dto.Name;
        existing.Sequence = dto.Sequence;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Success(mapper.Map<WorkflowStatusDto>(updated), "Workflow status updated");
    }

    [HttpDelete("{code}/{header}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string code, string header)
    {
        var existing = await repository.Find(x => x.Code == code && x.Header == header);
        if (existing is null) return NotFoundResponse($"Workflow status '{code}/{header}' not found.");

        await repository.Remove(existing);
        return NoContentResponse();
    }
}
