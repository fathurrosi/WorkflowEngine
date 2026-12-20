using Microsoft.AspNetCore.Mvc;
using UserManagement.Api.Common;
using UserManagement.Api.Contracts;
using UserManagement.Application.Abstractions.Services;
using UserManagement.Application.DTOs;
using UserManagement.Domain.Entities;
using DomainApplication = UserManagement.Domain.Entities.Application;

namespace UserManagement.Api.Controllers;

public abstract class CrudApiController<TEntity, TDto>(
    ICrudService<TEntity, TDto> service,
    string resourceName) : BaseApiController
    where TEntity : class
    where TDto : class
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TDto>>>> GetAll() =>
        Success(await service.GetAllAsync());

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApiResponse<TDto>>> GetById(long id)
    {
        var item = await service.GetByIdAsync(id);
        return item is null ? NotFoundResponse($"{resourceName} '{id}' not found.") : Success(item);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TDto>>> Create([FromBody] TDto dto) =>
        Created(await service.CreateAsync(dto), $"{resourceName} created");

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ApiResponse<TDto>>> Update(long id, [FromBody] TDto dto)
    {
        var updated = await service.UpdateAsync(id, dto);
        return updated is null ? NotFoundResponse($"{resourceName} '{id}' not found.") : Success(updated, $"{resourceName} updated");
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await service.DeleteAsync(id);
        return deleted ? NoContentResponse() : NotFoundResponse($"{resourceName} '{id}' not found.");
    }
}

[Route("api/v1/applications")]
public sealed class ApplicationsController(ICrudService<DomainApplication, ApplicationDto> service)
    : CrudApiController<DomainApplication, ApplicationDto>(service, "Application");

[Route("api/v1/application-clients")]
public sealed class ApplicationClientsController(ICrudService<ApplicationClient, ApplicationClientDto> service)
    : CrudApiController<ApplicationClient, ApplicationClientDto>(service, "ApplicationClient");

[Route("api/v1/roles")]
public sealed class RolesController(ICrudService<Role, RoleDto> service)
    : CrudApiController<Role, RoleDto>(service, "Role");

[Route("api/v1/permissions")]
public sealed class PermissionsController(ICrudService<Permission, PermissionDto> service)
    : CrudApiController<Permission, PermissionDto>(service, "Permission");

[Route("api/v1/role-permissions")]
public sealed class RolePermissionsController(ICrudService<RolePermission, RolePermissionDto> service)
    : CrudApiController<RolePermission, RolePermissionDto>(service, "RolePermission");

[Route("api/v1/menus")]
public sealed class MenusController(ICrudService<Menu, MenuDto> service)
    : CrudApiController<Menu, MenuDto>(service, "Menu");

[Route("api/v1/menu-permissions")]
public sealed class MenuPermissionsController(ICrudService<MenuPermission, MenuPermissionDto> service)
    : CrudApiController<MenuPermission, MenuPermissionDto>(service, "MenuPermission");

[Route("api/v1/user-applications")]
public sealed class UserApplicationsController(ICrudService<UserApplication, UserApplicationDto> service)
    : CrudApiController<UserApplication, UserApplicationDto>(service, "UserApplication");

[Route("api/v1/user-roles")]
public sealed class UserRolesController(ICrudService<UserRole, UserRoleDto> service)
    : CrudApiController<UserRole, UserRoleDto>(service, "UserRole");

[Route("api/v1/user-sessions")]
public sealed class UserSessionsController(ICrudService<UserSession, UserSessionDto> service)
    : CrudApiController<UserSession, UserSessionDto>(service, "UserSession");

[Route("api/v1/audit-logs")]
public sealed class AuditLogsController(ICrudService<AuditLog, AuditLogDto> service)
    : CrudApiController<AuditLog, AuditLogDto>(service, "AuditLog");

