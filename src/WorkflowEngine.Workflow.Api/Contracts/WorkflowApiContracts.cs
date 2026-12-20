using System.ComponentModel.DataAnnotations;

namespace WorkflowEngine.Workflow.Api.Contracts;

public sealed record RoleRequest(
    [Required] string RoleType,
    string? RoleName = null,
    string? RoleHandler = null);

public sealed record StepRuleRequest(
    [Required] string Label,
    string? Status = null,
    bool Wta = false,
    int? ToStepSeq = null);

public sealed record StepRequest(
    int Seq,
    [Required] string Name,
    string? Type = "TASK",
    string? Handler = null,
    int Expire = 0,
    string? TaskTitleTmpl = null,
    string? TaskDescTmpl = null,
    bool IsParallel = false,
    int? ParallelGroupId = null,
    IReadOnlyList<RoleRequest>? Roles = null,
    IReadOnlyList<StepRuleRequest>? Rules = null);

public sealed record CreateWorkflowProfileRequest(
    [Required] string ProfileName,
    string? ProfileStatus,
    string? Actor,
    [Required] IReadOnlyList<StepRequest> Steps);

public sealed record UpdateWorkflowProfileRequest(
    [Required] string ProfileName,
    [Required] string ProfileStatus,
    string? Actor,
    [Required] IReadOnlyList<StepRequest> Steps);

public sealed record StartWorkflowInstanceRequest(
    [Required] int ProfileId,
    string? RefObject = null,
    string? RefId = null,
    string? Actor = null);

public sealed record CompleteWorkflowTaskRequest(
    Guid? TaskId = null,
    int? RuleId = null,
    string? Outcome = null,
    string? Actor = null,
    string? Comment = null);

public sealed record UpdateWorkflowInstanceRequest(
    [Required] string Status,
    string? RefObject = null,
    string? RefId = null,
    string? Actor = null);
