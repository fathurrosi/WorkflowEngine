using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;
using WorkflowEngine.Workflow.Domain.Exceptions;

namespace WorkflowEngine.Workflow.Application.UseCases.Definitions;

public sealed record GetWorkflowProfilesQuery;
public sealed record GetWorkflowProfileByIdQuery(int Id);

public sealed class GetWorkflowProfilesHandler(IWorkflowProfileRepository repository)
{
    public async Task<IReadOnlyList<WorkflowProfileResponse>> HandleAsync(
        GetWorkflowProfilesQuery query,
        CancellationToken cancellationToken = default)
    {
        var profiles = await repository.GetAllAsync(cancellationToken);
        var stepIds = profiles.SelectMany(p => p.WorkflowSteps).Select(s => s.StepId);
        var rolesByStepId = await repository.GetRolesByStepIdsAsync(stepIds, cancellationToken);

        return profiles.Select(p => p.ToDto(rolesByStepId)).ToList();
    }
}

public sealed class GetWorkflowProfileByIdHandler(IWorkflowProfileRepository repository)
{
    public async Task<WorkflowProfileResponse> HandleAsync(
        GetWorkflowProfileByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var profile = await repository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowProfile), query.Id);

        var rolesByStepId = await repository.GetRolesByStepIdsAsync(
            profile.WorkflowSteps.Select(s => s.StepId),
            cancellationToken);

        return profile.ToDto(rolesByStepId);
    }
}
