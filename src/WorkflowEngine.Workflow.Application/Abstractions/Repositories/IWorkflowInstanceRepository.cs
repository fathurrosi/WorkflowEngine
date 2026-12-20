using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Application.Abstractions;

public interface IWorkflowInstanceRepository
{
    Task<WorkflowInstance?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WorkflowInstance>> GetAllAsync(
        int? profileId = null,
        string? status = null,
        CancellationToken cancellationToken = default);
    Task AddAsync(WorkflowInstance instance, CancellationToken cancellationToken = default);
    Task UpdateAsync(WorkflowInstance instance, CancellationToken cancellationToken = default);
    Task DeleteAsync(WorkflowInstance instance, CancellationToken cancellationToken = default);
}

