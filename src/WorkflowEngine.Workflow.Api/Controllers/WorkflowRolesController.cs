using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[ApiController]
[Route("api/v1/workflow-roles")]
public sealed class WorkflowRolesController(
    IGenericRepository<WorkflowRole> repository,
    IMapper mapper,
    IDateTimeProvider clock) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkflowRoleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowRoleDto>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Ok(mapper.Map<List<WorkflowRoleDto>>(items));
    }

    [HttpGet("by-step/{stepId:int}")]
    [ProducesResponseType<IReadOnlyList<WorkflowRoleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WorkflowRoleDto>>> GetByStep(int stepId)
    {
        var items = await repository.GetListAsync(x => x.StepId == stepId);
        return Ok(mapper.Map<List<WorkflowRoleDto>>(items));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<WorkflowRoleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowRoleDto>> GetById(int id)
    {
        var entity = await repository.FindNoTracking(x => x.RoleId == id);
        return entity is null ? NotFound() : Ok(mapper.Map<WorkflowRoleDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<WorkflowRoleDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<WorkflowRoleDto>> Create([FromBody] WorkflowRoleDto dto)
    {
        var entity = mapper.Map<WorkflowRole>(dto);
        entity.RoleId = 0;
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.RoleId }, mapper.Map<WorkflowRoleDto>(created));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<WorkflowRoleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkflowRoleDto>> Update(int id, [FromBody] WorkflowRoleDto dto)
    {
        var existing = await repository.Find(x => x.RoleId == id);
        if (existing is null) return NotFound();

        existing.StepId = dto.StepId;
        existing.RoleType = dto.RoleType;
        existing.RoleName = dto.RoleName;
        existing.RoleHandler = dto.RoleHandler;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Ok(mapper.Map<WorkflowRoleDto>(updated));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repository.Find(x => x.RoleId == id);
        if (existing is null) return NotFound();

        await repository.Remove(existing);
        return NoContent();
    }
}

