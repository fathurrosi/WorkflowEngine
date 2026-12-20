using Microsoft.AspNetCore.Mvc;
using UserManagement.Api.Common;
using UserManagement.Api.Contracts;
using UserManagement.Application.Abstractions.Services;
using UserManagement.Application.DTOs;

namespace UserManagement.Api.Controllers;

[Route("api/v1/users")]
public sealed class UsersController(IUserService service) : BaseApiController
{
    [HttpGet]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UserDto>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(cancellationToken);
        return Success(result);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType<ApiResponse<UserDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(long id, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        return result is null ? NotFoundResponse($"User '{id}' not found.") : Success(result);
    }

    [HttpPost]
    [ProducesResponseType<ApiResponse<UserDto>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Create([FromBody] UserDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return Created(created, "User created");
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType<ApiResponse<UserDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserDto>>> Update(long id, [FromBody] UserDto dto, CancellationToken cancellationToken)
    {
        var updated = await service.UpdateAsync(id, dto, cancellationToken);
        return updated is null ? NotFoundResponse($"User '{id}' not found.") : Success(updated, "User updated");
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var deleted = await service.DeleteAsync(id, cancellationToken);
        return deleted ? NoContentResponse() : NotFoundResponse($"User '{id}' not found.");
    }
}

