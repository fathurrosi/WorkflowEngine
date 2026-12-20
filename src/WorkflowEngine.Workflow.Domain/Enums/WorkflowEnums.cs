namespace WorkflowEngine.Workflow.Domain.Enums;

public enum WorkflowDefinitionStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public enum StepType
{
    Start = 0,
    Task = 1,
    Approval = 2,
    Condition = 3,
    End = 4
}

public enum InstanceStatus
{
    Running = 0,
    WaitingForApproval = 1,
    Completed = 2,
    Cancelled = 3,
    Failed = 4
}

public enum ExecutionAction
{
    Started = 0,
    Transitioned = 1,
    Approved = 2,
    Rejected = 3,
    Completed = 4,
    Cancelled = 5
}

