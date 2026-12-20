using WorkflowEngine.Workflow.Application.Abstractions.Services;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Application.UseCases.Definitions;

namespace WorkflowEngine.Workflow.Application.Services;

public sealed class WorkflowDefinitionService(
    GetWorkflowProfilesHandler getAllHandler,
    GetWorkflowProfileByIdHandler getByIdHandler,
    CreateWorkflowProfileHandler createHandler,
    UpdateWorkflowProfileHandler updateHandler,
    PublishWorkflowProfileHandler publishHandler,
    DeleteWorkflowProfileHandler deleteHandler) : IWorkflowDefinitionService
{
    public Task<IReadOnlyList<WorkflowProfileResponse>> GetAllAsync(CancellationToken cancellationToken = default) =>
        getAllHandler.HandleAsync(new GetWorkflowProfilesQuery(), cancellationToken);

    public Task<WorkflowProfileResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        getByIdHandler.HandleAsync(new GetWorkflowProfileByIdQuery(id), cancellationToken);

    public Task<WorkflowProfileResponse> CreateAsync(CreateWorkflowProfileCommand command, CancellationToken cancellationToken = default) =>
        createHandler.HandleAsync(command, cancellationToken);

    public Task<WorkflowProfileResponse> UpdateAsync(UpdateWorkflowProfileCommand command, CancellationToken cancellationToken = default) =>
        updateHandler.HandleAsync(command, cancellationToken);

    public Task<WorkflowProfileResponse> PublishAsync(PublishWorkflowProfileCommand command, CancellationToken cancellationToken = default) =>
        publishHandler.HandleAsync(command, cancellationToken);

    public Task DeleteAsync(DeleteWorkflowProfileCommand command, CancellationToken cancellationToken = default) =>
        deleteHandler.HandleAsync(command, cancellationToken);
}

