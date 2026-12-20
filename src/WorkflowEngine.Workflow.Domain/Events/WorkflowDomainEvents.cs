using WorkflowEngine.Workflow.Domain.Common;

namespace WorkflowEngine.Workflow.Domain.Events;

public sealed record WorkflowPublishedDomainEvent(
    Guid WorkflowDefinitionId,
    string Name,
    int Version,
    DateTime OccurredAtUtc) : IDomainEvent;

public sealed record WorkflowInstanceStartedDomainEvent(
    Guid WorkflowInstanceId,
    Guid WorkflowDefinitionId,
    string StartedBy,
    DateTime OccurredAtUtc) : IDomainEvent;

public sealed record WorkflowStepTransitionedDomainEvent(
    Guid WorkflowInstanceId,
    string FromStepKey,
    string ToStepKey,
    string Actor,
    DateTime OccurredAtUtc) : IDomainEvent;

public sealed record WorkflowInstanceCompletedDomainEvent(
    Guid WorkflowInstanceId,
    Guid WorkflowDefinitionId,
    DateTime OccurredAtUtc) : IDomainEvent;

