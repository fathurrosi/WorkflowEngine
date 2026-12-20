using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Application.UseCases.Definitions;

namespace WorkflowEngine.Workflow.Application.Abstractions.Services;

public interface IWorkflowDefinitionService
{
    Task<IReadOnlyList<WorkflowProfileResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WorkflowProfileResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<WorkflowProfileResponse> CreateAsync(CreateWorkflowProfileCommand command, CancellationToken cancellationToken = default);
    Task<WorkflowProfileResponse> UpdateAsync(UpdateWorkflowProfileCommand command, CancellationToken cancellationToken = default);
    Task<WorkflowProfileResponse> PublishAsync(PublishWorkflowProfileCommand command, CancellationToken cancellationToken = default);
    Task DeleteAsync(DeleteWorkflowProfileCommand command, CancellationToken cancellationToken = default);
}

