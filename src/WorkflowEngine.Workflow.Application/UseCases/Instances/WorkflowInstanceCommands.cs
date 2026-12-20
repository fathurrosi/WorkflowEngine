using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;
using WorkflowEngine.Workflow.Domain.Exceptions;

namespace WorkflowEngine.Workflow.Application.UseCases.Instances;

public sealed record StartWorkflowInstanceCommand(
    int ProfileId,
    string? RefObject,
    string? RefId,
    string? Actor);

public sealed record CompleteWorkflowTaskCommand(
    Guid InstanceId,
    Guid? TaskId,
    int? RuleId,
    string? Outcome,
    string? Actor,
    string? Comment = null);

public sealed record UpdateWorkflowInstanceCommand(
    Guid InstanceId,
    string Status,
    string? RefObject,
    string? RefId,
    string? Actor);

public sealed record DeleteWorkflowInstanceCommand(Guid InstanceId);

public sealed class StartWorkflowInstanceHandler(
    IWorkflowProfileRepository profileRepository,
    IWorkflowInstanceRepository instanceRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    public async Task<WorkflowInstanceResponse> HandleAsync(
        StartWorkflowInstanceCommand command,
        CancellationToken cancellationToken = default)
    {
        var profile = await profileRepository.GetByIdAsync(command.ProfileId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowProfile), command.ProfileId);

        if (profile.WorkflowSteps.Count == 0)
        {
            throw new InvalidWorkflowStateException(
                $"Cannot start instance for profile '{profile.ProfileName}' because it has no steps.");
        }

        var now = clock.UtcNow;
        var firstStep = profile.WorkflowSteps.OrderBy(s => s.StepSeq).First();
        var rolesByStepId = await profileRepository.GetRolesByStepIdsAsync([firstStep.StepId], cancellationToken);
        var roles = rolesByStepId.TryGetValue(firstStep.StepId, out var rList) ? rList : [];

        var instanceId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        var task = new WorkflowTask
        {
            TaskId = taskId,
            InstanceId = instanceId,
            TaskTitle = firstStep.StepTaskTitleTmpl ?? firstStep.StepName,
            TaskDesc = firstStep.StepTaskDescTmpl ?? $"Step {firstStep.StepSeq}: {firstStep.StepName}",
            TaskStartDate = now,
            TaskDueDate = firstStep.StepExpire > 0 ? now.AddDays(firstStep.StepExpire) : null,
            TaskRefObject = command.RefObject,
            TaskRefId = command.RefId,
            TaskStatus = "OPEN",
            CreatedDate = now,
            UpdatedDate = now,
            CreatedBy = command.Actor,
            UpdatedBy = command.Actor,
            WorkflowTaskAssignees = roles.Select((r, idx) => new WorkflowTaskAssignee
            {
                TaskId = taskId,
                AssigneeSeq = idx + 1,
                TaskAssigneeType = r.RoleType,
                TaskAssigneeValue = r.RoleName ?? r.RoleType,
                CreatedDate = now,
                UpdatedDate = now,
                CreatedBy = command.Actor,
                UpdatedBy = command.Actor
            }).ToList()
        };

        var instance = new WorkflowInstance
        {
            InstanceId = instanceId,
            ProfileId = profile.ProfileId,
            InstanceRefObject = command.RefObject,
            InstanceRefId = command.RefId,
            InstanceStatus = "RUNNING",
            CreatedDate = now,
            UpdatedDate = now,
            CreatedBy = command.Actor,
            UpdatedBy = command.Actor,
            WorkflowTasks = [task]
        };

        await instanceRepository.AddAsync(instance, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return instance.ToDto(profile.ProfileName);
    }
}

public sealed class CompleteWorkflowTaskHandler(
    IWorkflowProfileRepository profileRepository,
    IWorkflowInstanceRepository instanceRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    public async Task<WorkflowInstanceResponse> HandleAsync(
        CompleteWorkflowTaskCommand command,
        CancellationToken cancellationToken = default)
    {
        var instance = await instanceRepository.GetByIdAsync(command.InstanceId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowInstance), command.InstanceId);

        var profile = await profileRepository.GetByIdAsync(instance.ProfileId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowProfile), instance.ProfileId);

        var now = clock.UtcNow;
        var openTask = (command.TaskId.HasValue
            ? instance.WorkflowTasks.FirstOrDefault(t => t.TaskId == command.TaskId.Value)
            : instance.WorkflowTasks.FirstOrDefault(t => string.Equals(t.TaskStatus, "OPEN", StringComparison.OrdinalIgnoreCase)))
            ?? throw new InvalidWorkflowStateException("No open task found on this workflow instance.");

        var currentStep = profile.WorkflowSteps.FirstOrDefault(s =>
            string.Equals(openTask.TaskTitle, s.StepTaskTitleTmpl ?? s.StepName, StringComparison.OrdinalIgnoreCase));

        WorkflowStepRule? selectedRule = null;
        if (currentStep is not null)
        {
            if (command.RuleId.HasValue)
            {
                selectedRule = currentStep.WorkflowStepRules.FirstOrDefault(r => r.StepRuleId == command.RuleId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(command.Outcome))
            {
                selectedRule = currentStep.WorkflowStepRules.FirstOrDefault(r =>
                    string.Equals(r.StepRuleLabel, command.Outcome.Trim(), StringComparison.OrdinalIgnoreCase));
            }
            else if (currentStep.WorkflowStepRules.Count == 1)
            {
                selectedRule = currentStep.WorkflowStepRules.First();
            }
        }

        openTask.TaskStatus = string.IsNullOrWhiteSpace(selectedRule?.StepRuleStatus)
            ? "COMPLETED"
            : selectedRule.StepRuleStatus.Trim().ToUpperInvariant();
        openTask.ExecutorId = command.Actor;
        openTask.ExecutorName = command.Actor;
        openTask.ExecutorComment = command.Comment;
        openTask.UpdatedDate = now;
        openTask.UpdatedBy = command.Actor;

        WorkflowStep? nextStep = null;
        if (selectedRule?.StepRuleToStepId is int toStepId)
        {
            nextStep = profile.WorkflowSteps.FirstOrDefault(s => s.StepId == toStepId);
        }
        else if (currentStep is not null && selectedRule is null)
        {
            nextStep = profile.WorkflowSteps
                .Where(s => s.StepSeq > currentStep.StepSeq)
                .OrderBy(s => s.StepSeq)
                .FirstOrDefault();
        }

        if (nextStep is not null)
        {
            var rolesByStepId = await profileRepository.GetRolesByStepIdsAsync([nextStep.StepId], cancellationToken);
            var roles = rolesByStepId.TryGetValue(nextStep.StepId, out var rList) ? rList : [];
            var nextTaskId = Guid.NewGuid();

            instance.WorkflowTasks.Add(new WorkflowTask
            {
                TaskId = nextTaskId,
                InstanceId = instance.InstanceId,
                TaskTitle = nextStep.StepTaskTitleTmpl ?? nextStep.StepName,
                TaskDesc = nextStep.StepTaskDescTmpl ?? $"Step {nextStep.StepSeq}: {nextStep.StepName}",
                TaskStartDate = now,
                TaskDueDate = nextStep.StepExpire > 0 ? now.AddDays(nextStep.StepExpire) : null,
                TaskRefObject = instance.InstanceRefObject,
                TaskRefId = instance.InstanceRefId,
                TaskStatus = "OPEN",
                CreatedDate = now,
                UpdatedDate = now,
                CreatedBy = command.Actor,
                UpdatedBy = command.Actor,
                WorkflowTaskAssignees = roles.Select((r, idx) => new WorkflowTaskAssignee
                {
                    TaskId = nextTaskId,
                    AssigneeSeq = idx + 1,
                    TaskAssigneeType = r.RoleType,
                    TaskAssigneeValue = r.RoleName ?? r.RoleType,
                    CreatedDate = now,
                    UpdatedDate = now,
                    CreatedBy = command.Actor,
                    UpdatedBy = command.Actor
                }).ToList()
            });
        }
        else
        {
            instance.InstanceStatus = selectedRule?.StepRuleLabel.Contains("Reject", StringComparison.OrdinalIgnoreCase) == true
                ? "REJECTED"
                : "COMPLETED";
            instance.UpdatedDate = now;
            instance.UpdatedBy = command.Actor;
        }

        await instanceRepository.UpdateAsync(instance, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return instance.ToDto(profile.ProfileName);
    }
}

public sealed class UpdateWorkflowInstanceHandler(
    IWorkflowInstanceRepository instanceRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    public async Task<WorkflowInstanceResponse> HandleAsync(
        UpdateWorkflowInstanceCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Status))
        {
            throw new WorkflowValidationException("INSTANCE_STATUS cannot be empty.");
        }

        var instance = await instanceRepository.GetByIdAsync(command.InstanceId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowInstance), command.InstanceId);

        var now = clock.UtcNow;
        instance.InstanceStatus = command.Status.Trim().ToUpperInvariant();
        instance.InstanceRefObject = command.RefObject;
        instance.InstanceRefId = command.RefId;
        instance.UpdatedDate = now;
        instance.UpdatedBy = command.Actor;

        await instanceRepository.UpdateAsync(instance, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return instance.ToDto();
    }
}

public sealed class DeleteWorkflowInstanceHandler(
    IWorkflowInstanceRepository instanceRepository,
    IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(
        DeleteWorkflowInstanceCommand command,
        CancellationToken cancellationToken = default)
    {
        var instance = await instanceRepository.GetByIdAsync(command.InstanceId, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowInstance), command.InstanceId);

        await instanceRepository.DeleteAsync(instance, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
