using Microsoft.Extensions.Logging;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Domain.Common;

namespace WorkflowEngine.Workflow.Infrastructure.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

public sealed class InMemoryWorkflowEventPublisher(ILogger<InMemoryWorkflowEventPublisher> logger)
    : IWorkflowEventPublisher
{
    public Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Published workflow integration event {EventType} at {OccurredAtUtc}: {@Event}",
            domainEvent.GetType().Name,
            domainEvent.OccurredAtUtc,
            domainEvent);

        return Task.CompletedTask;
    }

    public async Task PublishManyAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            await PublishAsync(domainEvent, cancellationToken);
        }
    }
}

