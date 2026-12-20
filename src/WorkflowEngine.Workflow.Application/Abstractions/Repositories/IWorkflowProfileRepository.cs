using WorkflowEngine.Workflow.Domain.Entities;

namespace WorkflowEngine.Workflow.Application.Abstractions;

public interface IWorkflowProfileRepository
{
    Task<WorkflowProfile?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WorkflowProfile>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<int, List<WorkflowRole>>> GetRolesByStepIdsAsync(
        IEnumerable<int> stepIds,
        CancellationToken cancellationToken = default);
    Task AddRoleAsync(WorkflowRole role, CancellationToken cancellationToken = default);
    Task ClearStepsAsync(WorkflowProfile profile, CancellationToken cancellationToken = default);
    Task AddAsync(WorkflowProfile profile, CancellationToken cancellationToken = default);
    Task UpdateAsync(WorkflowProfile profile, CancellationToken cancellationToken = default);
    Task DeleteAsync(WorkflowProfile profile, CancellationToken cancellationToken = default);
}

