namespace frontend.mvc.Models;

public sealed class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}

public sealed class WorkflowRoleVm
{
    public int Id { get; set; }
    public int StepId { get; set; }
    public string RoleType { get; set; } = string.Empty;
    public string? RoleName { get; set; }
}

public sealed class WorkflowStepRuleVm
{
    public int Id { get; set; }
    public int StepId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? Status { get; set; }
    public bool Wta { get; set; }
    public int? ToStepId { get; set; }
}

public sealed class WorkflowStepVm
{
    public int Id { get; set; }
    public int ProfileId { get; set; }
    public int Seq { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Type { get; set; }
    public int Expire { get; set; }
    public List<WorkflowRoleVm> Roles { get; set; } = [];
    public List<WorkflowStepRuleVm> Rules { get; set; } = [];
}

public sealed class WorkflowProfileVm
{
    public int Id { get; set; }
    public string ProfileName { get; set; } = string.Empty;
    public string ProfileStatus { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public List<WorkflowStepVm> Steps { get; set; } = [];
}

public sealed class WorkflowTaskAssigneeVm
{
    public Guid TaskId { get; set; }
    public int Seq { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public sealed class WorkflowTaskVm
{
    public Guid Id { get; set; }
    public Guid? InstanceId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Desc { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Status { get; set; }
    public string? ExecutorName { get; set; }
    public string? ExecutorComment { get; set; }
    public List<WorkflowTaskAssigneeVm> Assignees { get; set; } = [];
}

public sealed class WorkflowInstanceVm
{
    public Guid Id { get; set; }
    public int ProfileId { get; set; }
    public string? ProfileName { get; set; }
    public string? RefObject { get; set; }
    public string? RefId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public List<WorkflowTaskVm> Tasks { get; set; } = [];
}

public sealed class UserVm
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public string? Password { get; set; }
}

public sealed class ApplicationVm
{
    public long Id { get; set; }
    public string ApplicationCode { get; set; } = string.Empty;
    public string ApplicationName { get; set; } = string.Empty;
    public string? BaseUrl { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class RoleVm
{
    public long Id { get; set; }
    public long ApplicationId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class MenuVm
{
    public long Id { get; set; }
    public long ApplicationId { get; set; }
    public string MenuCode { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Route { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class DashboardVm
{
    public bool WorkflowApiHealthy { get; set; }
    public bool UserManagementApiHealthy { get; set; }
    public int ProfileCount { get; set; }
    public int InstanceCount { get; set; }
    public int UserCount { get; set; }
    public int RoleCount { get; set; }
    public int ApplicationCount { get; set; }
    public List<WorkflowProfileVm> RecentProfiles { get; set; } = [];
    public List<WorkflowInstanceVm> RecentInstances { get; set; } = [];
}

