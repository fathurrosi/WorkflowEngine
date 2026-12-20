using Mapster;
using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Application.DTOs;

public sealed record WorkflowRoleResponse(
    int Id,
    int StepId,
    string RoleType,
    string? RoleName,
    string? RoleHandler);

public sealed record WorkflowStepRuleResponse(
    int Id,
    int StepId,
    string Label,
    string? Status,
    bool Wta,
    int? ToStepId);

public sealed record WorkflowStepResponse(
    int Id,
    int ProfileId,
    int Seq,
    string Name,
    string? Type,
    string? Handler,
    int Expire,
    string? TaskTitleTmpl,
    string? TaskDescTmpl,
    bool IsParallel,
    int? ParallelGroupId,
    IReadOnlyList<WorkflowRoleResponse> Roles,
    IReadOnlyList<WorkflowStepRuleResponse> Rules);

public sealed record WorkflowProfileResponse(
    int Id,
    string ProfileName,
    string ProfileStatus,
    DateTime? CreatedDate,
    DateTime? UpdatedDate,
    string? CreatedBy,
    string? UpdatedBy,
    IReadOnlyList<WorkflowStepResponse> Steps);

public sealed record WorkflowTaskAssigneeResponse(
    Guid TaskId,
    int Seq,
    string Type,
    string Value);

public sealed record WorkflowTaskResponse(
    Guid Id,
    Guid? InstanceId,
    string Title,
    string? Desc,
    DateTime? StartDate,
    DateTime? DueDate,
    string? Status,
    string? ExecutorName,
    string? ExecutorComment,
    IReadOnlyList<WorkflowTaskAssigneeResponse> Assignees);

public sealed record WorkflowInstanceResponse(
    Guid Id,
    int ProfileId,
    string? ProfileName,
    string? RefObject,
    string? RefId,
    string Status,
    DateTime? CreatedDate,
    DateTime? UpdatedDate,
    string? CreatedBy,
    IReadOnlyList<WorkflowTaskResponse> Tasks);

public static class WorkflowMappings
{
    private static int _initialized;

    private static void EnsureConfigured()
    {
        if (Interlocked.Exchange(ref _initialized, 1) == 0)
        {
            MappingConfig.RegisterMappings(TypeAdapterConfig.GlobalSettings);
        }
    }

    public static WorkflowProfileResponse ToDto(
        this WorkflowProfile profile,
        IReadOnlyDictionary<int, List<WorkflowRole>>? rolesByStepId = null)
    {
        EnsureConfigured();
        var dto = profile.Adapt<WorkflowProfileResponse>();

        if (rolesByStepId is null || dto.Steps.Count == 0)
        {
            return dto;
        }

        var stepsWithRoles = dto.Steps
            .Select(step =>
            {
                if (!rolesByStepId.TryGetValue(step.Id, out var roles) || roles.Count == 0)
                {
                    return step;
                }

                return step with { Roles = roles.Adapt<List<WorkflowRoleResponse>>() };
            })
            .ToList();

        return dto with { Steps = stepsWithRoles };
    }

    public static WorkflowInstanceResponse ToDto(this WorkflowInstance instance, string? profileName = null)
    {
        EnsureConfigured();
        var dto = instance.Adapt<WorkflowInstanceResponse>();
        return profileName is null ? dto : dto with { ProfileName = profileName };
    }
}
