using WorkflowEngine.Workflow.Application.Abstractions.Services;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Application.UseCases.Instances;

namespace WorkflowEngine.Workflow.Application.Services;

public sealed class WorkflowInstanceService(
    GetWorkflowInstancesHandler getAllHandler,
    GetWorkflowInstanceByIdHandler getByIdHandler,
    StartWorkflowInstanceHandler startHandler,
    CompleteWorkflowTaskHandler completeTaskHandler,
    UpdateWorkflowInstanceHandler updateHandler,
    DeleteWorkflowInstanceHandler deleteHandler) : IWorkflowInstanceService
{
    public Task<IReadOnlyList<WorkflowInstanceResponse>> GetAllAsync(
        GetWorkflowInstancesQuery query,
        CancellationToken cancellationToken = default) =>
        getAllHandler.HandleAsync(query, cancellationToken);

    public Task<WorkflowInstanceResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        getByIdHandler.HandleAsync(new GetWorkflowInstanceByIdQuery(id), cancellationToken);

    public Task<WorkflowInstanceResponse> StartAsync(
        StartWorkflowInstanceCommand command,
        CancellationToken cancellationToken = default) =>
        startHandler.HandleAsync(command, cancellationToken);

    public Task<WorkflowInstanceResponse> CompleteTaskAsync(
        CompleteWorkflowTaskCommand command,
        CancellationToken cancellationToken = default) =>
        completeTaskHandler.HandleAsync(command, cancellationToken);

    public Task<WorkflowInstanceResponse> UpdateAsync(
        UpdateWorkflowInstanceCommand command,
        CancellationToken cancellationToken = default) =>
        updateHandler.HandleAsync(command, cancellationToken);

    public Task DeleteAsync(
        DeleteWorkflowInstanceCommand command,
        CancellationToken cancellationToken = default) =>
        deleteHandler.HandleAsync(command, cancellationToken);
}

