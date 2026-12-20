using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;
using WorkflowEngine.Workflow.Domain.Exceptions;

namespace WorkflowEngine.Workflow.Application.UseCases.Definitions;

public sealed record RoleInput(
    string RoleType,
    string? RoleName = null,
    string? RoleHandler = null);

public sealed record StepRuleInput(
    string Label,
    string? Status = null,
    bool Wta = false,
    int? ToStepSeq = null);

public sealed record StepInput(
    int Seq,
    string Name,
    string? Type = "TASK",
    string? Handler = null,
    int Expire = 0,
    string? TaskTitleTmpl = null,
    string? TaskDescTmpl = null,
    bool IsParallel = false,
    int? ParallelGroupId = null,
    IReadOnlyList<RoleInput>? Roles = null,
    IReadOnlyList<StepRuleInput>? Rules = null);

public sealed record CreateWorkflowProfileCommand(
    string ProfileName,
    string? ProfileStatus,
    string? Actor,
    IReadOnlyList<StepInput> Steps);

public sealed record UpdateWorkflowProfileCommand(
    int Id,
    string ProfileName,
    string ProfileStatus,
    string? Actor,
    IReadOnlyList<StepInput> Steps);

public sealed record PublishWorkflowProfileCommand(int Id, string? Actor);
public sealed record DeleteWorkflowProfileCommand(int Id);

internal static class WorkflowProfileBuilderHelper
{
    public static async Task<IReadOnlyDictionary<int, List<WorkflowRole>>> PersistStepsRolesAndRulesAsync(
        WorkflowProfile profile,
        IReadOnlyList<StepInput> steps,
        string? actor,
        DateTime now,
        IWorkflowProfileRepository repository,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        var stepMap = new Dictionary<int, (WorkflowStep Step, StepInput Input)>();

        foreach (var s in steps.OrderBy(x => x.Seq))
        {
            if (string.IsNullOrWhiteSpace(s.Name))
            {
                throw new WorkflowValidationException("STEP_NAME cannot be empty.");
            }

            var step = new WorkflowStep
            {
                ProfileId = profile.ProfileId,
                StepSeq = s.Seq,
                StepName = s.Name.Trim(),
                StepType = string.IsNullOrWhiteSpace(s.Type) ? "TASK" : s.Type.Trim(),
                StepHandler = s.Handler,
                StepExpire = s.Expire,
                StepTaskTitleTmpl = s.TaskTitleTmpl,
                StepTaskDescTmpl = s.TaskDescTmpl,
                CreatedDate = now,
                UpdatedDate = now,
                CreatedBy = actor,
                UpdatedBy = actor
            };

            profile.WorkflowSteps.Add(step);
            stepMap[s.Seq] = (step, s);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolesByStepId = new Dictionary<int, List<WorkflowRole>>();
        var hasExtra = false;

        foreach (var (_, (step, input)) in stepMap)
        {
            if (input.Roles is not null)
            {
                var roleList = new List<WorkflowRole>();
                foreach (var r in input.Roles)
                {
                    if (string.IsNullOrWhiteSpace(r.RoleType))
                    {
                        throw new WorkflowValidationException("ROLE_TYPE cannot be empty.");
                    }

                    var role = new WorkflowRole
                    {
                        StepId = step.StepId,
                        RoleType = r.RoleType.Trim(),
                        RoleName = r.RoleName,
                        RoleHandler = r.RoleHandler,
                        CreatedDate = now,
                        UpdatedDate = now,
                        CreatedBy = actor,
                        UpdatedBy = actor
                    };

                    await repository.AddRoleAsync(role, cancellationToken);
                    roleList.Add(role);
                    hasExtra = true;
                }
                rolesByStepId[step.StepId] = roleList;
            }

            if (input.Rules is not null)
            {
                foreach (var ruleInput in input.Rules)
                {
                    if (string.IsNullOrWhiteSpace(ruleInput.Label))
                    {
                        throw new WorkflowValidationException("STEP_RULE_LABEL cannot be empty.");
                    }

                    int? toStepId = ruleInput.ToStepSeq.HasValue && stepMap.TryGetValue(ruleInput.ToStepSeq.Value, out var target)
                        ? target.Step.StepId
                        : null;

                    step.WorkflowStepRules.Add(new WorkflowStepRule
                    {
                        StepId = step.StepId,
                        StepRuleLabel = ruleInput.Label.Trim(),
                        StepRuleStatus = ruleInput.Status,
                        StepRuleWta = ruleInput.Wta,
                        StepRuleToStepId = toStepId,
                        CreatedDate = now,
                        UpdatedDate = now,
                        CreatedBy = actor,
                        UpdatedBy = actor
                    });
                    hasExtra = true;
                }
            }
        }

        if (hasExtra)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return rolesByStepId;
    }
}

public sealed class CreateWorkflowProfileHandler(
    IWorkflowProfileRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    public async Task<WorkflowProfileResponse> HandleAsync(
        CreateWorkflowProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.ProfileName))
        {
            throw new WorkflowValidationException("PROFILE_NAME cannot be empty.");
        }

        var now = clock.UtcNow;
        var profile = new WorkflowProfile
        {
            ProfileName = command.ProfileName.Trim(),
            ProfileStatus = string.IsNullOrWhiteSpace(command.ProfileStatus)
                ? "DRAFT"
                : command.ProfileStatus.Trim().ToUpperInvariant(),
            CreatedDate = now,
            UpdatedDate = now,
            CreatedBy = command.Actor,
            UpdatedBy = command.Actor
        };

        await repository.AddAsync(profile, cancellationToken);
        var rolesByStepId = await WorkflowProfileBuilderHelper.PersistStepsRolesAndRulesAsync(
            profile,
            command.Steps,
            command.Actor,
            now,
            repository,
            unitOfWork,
            cancellationToken);

        return profile.ToDto(rolesByStepId);
    }
}

public sealed class UpdateWorkflowProfileHandler(
    IWorkflowProfileRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    public async Task<WorkflowProfileResponse> HandleAsync(
        UpdateWorkflowProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.ProfileName))
        {
            throw new WorkflowValidationException("PROFILE_NAME cannot be empty.");
        }

        var profile = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowProfile), command.Id);

        var now = clock.UtcNow;
        profile.ProfileName = command.ProfileName.Trim();
        profile.ProfileStatus = string.IsNullOrWhiteSpace(command.ProfileStatus)
            ? profile.ProfileStatus
            : command.ProfileStatus.Trim().ToUpperInvariant();
        profile.UpdatedDate = now;
        profile.UpdatedBy = command.Actor;

        await repository.ClearStepsAsync(profile, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolesByStepId = await WorkflowProfileBuilderHelper.PersistStepsRolesAndRulesAsync(
            profile,
            command.Steps,
            command.Actor,
            now,
            repository,
            unitOfWork,
            cancellationToken);

        return profile.ToDto(rolesByStepId);
    }
}

public sealed class PublishWorkflowProfileHandler(
    IWorkflowProfileRepository repository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    public async Task<WorkflowProfileResponse> HandleAsync(
        PublishWorkflowProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        var profile = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowProfile), command.Id);

        if (profile.WorkflowSteps.Count == 0)
        {
            throw new WorkflowValidationException("Workflow profile must have at least one step before activating.");
        }

        profile.ProfileStatus = "ACTIVE";
        profile.UpdatedDate = clock.UtcNow;
        profile.UpdatedBy = command.Actor;

        await repository.UpdateAsync(profile, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolesByStepId = await repository.GetRolesByStepIdsAsync(
            profile.WorkflowSteps.Select(s => s.StepId),
            cancellationToken);

        return profile.ToDto(rolesByStepId);
    }
}

public sealed class DeleteWorkflowProfileHandler(
    IWorkflowProfileRepository repository,
    IWorkflowInstanceRepository instanceRepository,
    IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(
        DeleteWorkflowProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        var profile = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowProfile), command.Id);

        var instances = await instanceRepository.GetAllAsync(command.Id, null, cancellationToken);
        if (instances.Any())
        {
            throw new InvalidWorkflowStateException(
                "Cannot delete a workflow profile that still has workflow instances.");
        }

        await repository.DeleteAsync(profile, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
