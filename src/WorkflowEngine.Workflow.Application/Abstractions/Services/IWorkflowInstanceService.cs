using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Application.UseCases.Instances;

namespace WorkflowEngine.Workflow.Application.Abstractions.Services;

public interface IWorkflowInstanceService
{
    Task<IReadOnlyList<WorkflowInstanceResponse>> GetAllAsync(GetWorkflowInstancesQuery query, CancellationToken cancellationToken = default);
    Task<WorkflowInstanceResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WorkflowInstanceResponse> StartAsync(StartWorkflowInstanceCommand command, CancellationToken cancellationToken = default);
    Task<WorkflowInstanceResponse> CompleteTaskAsync(CompleteWorkflowTaskCommand command, CancellationToken cancellationToken = default);
    Task<WorkflowInstanceResponse> UpdateAsync(UpdateWorkflowInstanceCommand command, CancellationToken cancellationToken = default);
    Task DeleteAsync(DeleteWorkflowInstanceCommand command, CancellationToken cancellationToken = default);
}

