using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/workflow-roles")]
public sealed class WorkflowRolesController(
    IGenericRepository<WorkflowRole> repository,
    IMapper mapper,
    IDateTimeProvider clock) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowRoleDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowRoleDto>>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Success<IReadOnlyList<WorkflowRoleDto>>(mapper.Map<List<WorkflowRoleDto>>(items));
    }

    [HttpGet("by-step/{stepId:int}")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowRoleDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowRoleDto>>>> GetByStep(int stepId)
    {
        var items = await repository.GetListAsync(x => x.StepId == stepId);
        return Success<IReadOnlyList<WorkflowRoleDto>>(mapper.Map<List<WorkflowRoleDto>>(items));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowRoleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowRoleDto>>> GetById(int id)
    {
        var entity = await repository.FindNoTracking(x => x.RoleId == id);
        return entity is null
            ? NotFoundResponse($"Workflow role '{id}' not found.")
            : Success(mapper.Map<WorkflowRoleDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowRoleDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<WorkflowRoleDto>>> Create([FromBody] WorkflowRoleDto dto)
    {
        var entity = mapper.Map<WorkflowRole>(dto);
        entity.RoleId = 0;
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return Created(mapper.Map<WorkflowRoleDto>(created), "Workflow role created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowRoleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowRoleDto>>> Update(int id, [FromBody] WorkflowRoleDto dto)
    {
        var existing = await repository.Find(x => x.RoleId == id);
        if (existing is null) return NotFoundResponse($"Workflow role '{id}' not found.");

        existing.StepId = dto.StepId;
        existing.RoleType = dto.RoleType;
        existing.RoleName = dto.RoleName;
        existing.RoleHandler = dto.RoleHandler;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Success(mapper.Map<WorkflowRoleDto>(updated), "Workflow role updated");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repository.Find(x => x.RoleId == id);
        if (existing is null) return NotFoundResponse($"Workflow role '{id}' not found.");

        await repository.Remove(existing);
        return NoContentResponse();
    }
}
