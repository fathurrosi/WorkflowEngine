using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("api/v1/workflow-profiles")]
public sealed class WorkflowProfilesController(
    IGenericRepository<WorkflowProfile> repository,
    IMapper mapper,
    IDateTimeProvider clock) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkflowProfileDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowProfileDto>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Ok(mapper.Map<List<WorkflowProfileDto>>(items));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<WorkflowProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowProfileDto>> GetById(int id)
    {
        var entity = await repository.FindNoTracking(x => x.ProfileId == id);
        return entity is null ? NotFound() : Ok(mapper.Map<WorkflowProfileDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<WorkflowProfileDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<WorkflowProfileDto>> Create([FromBody] WorkflowProfileDto dto)
    {
        var entity = mapper.Map<WorkflowProfile>(dto);
        entity.ProfileId = 0;
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.ProfileId }, mapper.Map<WorkflowProfileDto>(created));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<WorkflowProfileDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowProfileDto>> Update(int id, [FromBody] WorkflowProfileDto dto)
    {
        var existing = await repository.Find(x => x.ProfileId == id);
        if (existing is null) return NotFound();

        existing.ProfileName = dto.ProfileName;
        existing.ProfileStatus = dto.ProfileStatus;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Ok(mapper.Map<WorkflowProfileDto>(updated));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repository.Find(x => x.ProfileId == id);
        if (existing is null) return NotFound();

        await repository.Remove(existing);
        return NoContent();
    }
}

