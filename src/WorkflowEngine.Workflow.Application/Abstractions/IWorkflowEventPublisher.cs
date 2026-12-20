 
using WorkflowEngine.Workflow.Domain.Common;

namespace WorkflowEngine.Workflow.Application.Abstractions
{
    public interface IWorkflowEventPublisher
    {
        Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
        Task PublishManyAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
    }

}
