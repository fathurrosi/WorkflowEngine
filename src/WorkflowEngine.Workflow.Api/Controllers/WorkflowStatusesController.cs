using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("api/v1/workflow-statuses")]
public sealed class WorkflowStatusesController(
    IGenericRepository<WorkflowStatus> repository,
    IMapper mapper,
    IDateTimeProvider clock) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkflowStatusDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowStatusDto>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Ok(mapper.Map<List<WorkflowStatusDto>>(items));
    }

    [HttpGet("{code}/{header}")]
    [ProducesResponseType<WorkflowStatusDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowStatusDto>> GetById(string code, string header)
    {
        var entity = await repository.FindNoTracking(x => x.Code == code && x.Header == header);
        return entity is null ? NotFound() : Ok(mapper.Map<WorkflowStatusDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<WorkflowStatusDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<WorkflowStatusDto>> Create([FromBody] WorkflowStatusDto dto)
    {
        var entity = mapper.Map<WorkflowStatus>(dto);
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return CreatedAtAction(
            nameof(GetById),
            new { code = created.Code, header = created.Header },
            mapper.Map<WorkflowStatusDto>(created));
    }

    [HttpPut("{code}/{header}")]
    [ProducesResponseType<WorkflowStatusDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowStatusDto>> Update(
        string code,
        string header,
        [FromBody] WorkflowStatusDto dto)
    {
        var existing = await repository.Find(x => x.Code == code && x.Header == header);
        if (existing is null) return NotFound();

        existing.Name = dto.Name;
        existing.Sequence = dto.Sequence;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Ok(mapper.Map<WorkflowStatusDto>(updated));
    }

    [HttpDelete("{code}/{header}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string code, string header)
    {
        var existing = await repository.Find(x => x.Code == code && x.Header == header);
        if (existing is null) return NotFound();

        await repository.Remove(existing);
        return NoContent();
    }
}

