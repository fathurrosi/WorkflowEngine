using UserManagement.Domain.Entities;

namespace UserManagement.Application.DTOs;

public sealed class UserDto : BaseDto<User>
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }

    [IgnoreMapping]
    public string? Password { get; set; }
}

public sealed class ApplicationDto : BaseDto<Domain.Entities.Application>
{
    public long Id { get; set; }
    public string ApplicationCode { get; set; } = string.Empty;
    public string ApplicationName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? BaseUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class ApplicationClientDto : BaseDto<ApplicationClient>
{
    public long Id { get; set; }
    public long ApplicationId { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ClientType { get; set; } = string.Empty;
    public string? AllowedGrantTypes { get; set; }
    public bool IsConfidential { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public sealed class RoleDto : BaseDto<Role>
{
    public long Id { get; set; }
    public long ApplicationId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? RoleLevel { get; set; }
    public bool IsSystemRole { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class PermissionDto : BaseDto<Permission>
{
    public long Id { get; set; }
    public long ApplicationId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PermissionGroup { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public sealed class RolePermissionDto : BaseDto<RolePermission>
{
    public long Id { get; set; }
    public long RoleId { get; set; }
    public long PermissionId { get; set; }
    public bool IsGranted { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public long? CreatedBy { get; set; }
}

public sealed class MenuDto : BaseDto<Menu>
{
    public long Id { get; set; }
    public long ApplicationId { get; set; }
    public long? ParentId { get; set; }
    public string MenuCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Route { get; set; }
    public string? Icon { get; set; }
    public string? CssClass { get; set; }
    public string? GroupTitle { get; set; }
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class MenuPermissionDto : BaseDto<MenuPermission>
{
    public long Id { get; set; }
    public long MenuId { get; set; }
    public long PermissionId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class UserApplicationDto : BaseDto<UserApplication>
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long ApplicationId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime JoinedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public sealed class UserRoleDto : BaseDto<UserRole>
{
    public long Id { get; set; }
    public long UserApplicationId { get; set; }
    public long RoleId { get; set; }
    public DateTime AssignedAt { get; set; }
    public long? AssignedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class UserSessionDto : BaseDto<UserSession>
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long ApplicationId { get; set; }
    public Guid SessionId { get; set; }
    public string? DeviceName { get; set; }
    public string? IpAddress { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? LastActivityAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? RevokedReason { get; set; }
}

public sealed class AuditLogDto : BaseDto<AuditLog>
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public long? ApplicationId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? EntityName { get; set; }
    public string? EntityId { get; set; }
    public string? Description { get; set; }
    public string? IpAddress { get; set; }
    public string? CorrelationId { get; set; }
    public DateTime CreatedAt { get; set; }
}

