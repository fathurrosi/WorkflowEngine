using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Application.DTOs;

public sealed class WorkflowProfileDto : BaseDto<WorkflowProfile>
{
    public int ProfileId { get; set; }
    public string ProfileName { get; set; } = string.Empty;
    public string ProfileStatus { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class WorkflowStepDto : BaseDto<WorkflowStep>
{
    public int StepId { get; set; }
    public int ProfileId { get; set; }
    public int StepSeq { get; set; }
    public string StepName { get; set; } = string.Empty;
    public string? StepType { get; set; }
    public string? StepHandler { get; set; }
    public int StepExpire { get; set; }
    public string? StepTaskTitleTmpl { get; set; }
    public string? StepTaskDescTmpl { get; set; }
    public string? StepOnTaskCreatedHandler { get; set; }
    public string? StepOnTaskCompletedHandler { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class WorkflowRoleDto : BaseDto<WorkflowRole>
{
    public int RoleId { get; set; }
    public int StepId { get; set; }
    public string RoleType { get; set; } = string.Empty;
    public string? RoleName { get; set; }
    public string? RoleHandler { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class WorkflowStepRuleDto : BaseDto<WorkflowStepRule>
{
    public int StepRuleId { get; set; }
    public int StepId { get; set; }
    public string StepRuleLabel { get; set; } = string.Empty;
    public string? StepRuleStatus { get; set; }
    public bool StepRuleWta { get; set; }
    public int? StepRuleToStepId { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class WorkflowInstanceDto : BaseDto<WorkflowInstance>
{
    public Guid InstanceId { get; set; }
    public int ProfileId { get; set; }
    public string? InstanceRefObject { get; set; }
    public string? InstanceRefId { get; set; }
    public string InstanceStatus { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class WorkflowTaskDto : BaseDto<WorkflowTask>
{
    public Guid TaskId { get; set; }
    public Guid? InstanceId { get; set; }
    public string TaskTitle { get; set; } = string.Empty;
    public string? TaskDesc { get; set; }
    public DateTime? TaskStartDate { get; set; }
    public DateTime? TaskDueDate { get; set; }
    public string? TaskUserControl { get; set; }
    public string? TaskRefObject { get; set; }
    public string? TaskRefId { get; set; }
    public string? ExecutorId { get; set; }
    public string? ExecutorName { get; set; }
    public string? ExecutorPositionId { get; set; }
    public string? ExecutorPositionTitle { get; set; }
    public string? ExecutorUnitId { get; set; }
    public string? ExecutorUnitName { get; set; }
    public string? ExecutorComment { get; set; }
    public Guid? TaskAlertId { get; set; }
    public string? TaskStatus { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class WorkflowTaskAssigneeDto : BaseDto<WorkflowTaskAssignee>
{
    public Guid TaskId { get; set; }
    public int AssigneeSeq { get; set; }
    public string TaskAssigneeType { get; set; } = string.Empty;
    public string TaskAssigneeValue { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}

public sealed class WorkflowStatusDto : BaseDto<WorkflowStatus>
{
    public string Code { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string Header { get; set; } = string.Empty;
    public int? Sequence { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}
