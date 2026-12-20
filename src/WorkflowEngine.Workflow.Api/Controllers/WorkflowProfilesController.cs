using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using WorkflowEngine.Workflow.Api.Common;
using WorkflowEngine.Workflow.Api.Contracts;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.Abstractions.Repositories;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Api.Controllers;

[Route("api/v1/workflow-profiles")]
public sealed class WorkflowProfilesController(
    IGenericRepository<WorkflowProfile> repository,
    IMapper mapper,
    IDateTimeProvider clock) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowProfileDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkflowProfileDto>>>> GetAll()
    {
        var items = await repository.GetListAsync();
        return Success<IReadOnlyList<WorkflowProfileDto>>(mapper.Map<List<WorkflowProfileDto>>(items));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowProfileDto>>> GetById(int id)
    {
        var entity = await repository.FindNoTracking(x => x.ProfileId == id);
        return entity is null
            ? NotFoundResponse($"Workflow profile '{id}' not found.")
            : Success(mapper.Map<WorkflowProfileDto>(entity));
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<WorkflowProfileDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<WorkflowProfileDto>>> Create([FromBody] WorkflowProfileDto dto)
    {
        var entity = mapper.Map<WorkflowProfile>(dto);
        entity.ProfileId = 0;
        entity.CreatedDate = clock.UtcNow;
        entity.UpdatedDate = clock.UtcNow;

        var created = await repository.AddAsync(entity);
        return Created(mapper.Map<WorkflowProfileDto>(created), "Workflow profile created");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<ApiResponse<WorkflowProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<WorkflowProfileDto>>> Update(int id, [FromBody] WorkflowProfileDto dto)
    {
        var existing = await repository.Find(x => x.ProfileId == id);
        if (existing is null) return NotFoundResponse($"Workflow profile '{id}' not found.");

        existing.ProfileName = dto.ProfileName;
        existing.ProfileStatus = dto.ProfileStatus;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedDate = clock.UtcNow;

        var updated = await repository.UpdateAsync(existing);
        return Success(mapper.Map<WorkflowProfileDto>(updated), "Workflow profile updated");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await repository.Find(x => x.ProfileId == id);
        if (existing is null) return NotFoundResponse($"Workflow profile '{id}' not found.");

        await repository.Remove(existing);
        return NoContentResponse();
    }
}
