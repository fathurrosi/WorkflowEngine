using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Application.DTOs;
using WorkflowEngine.Workflow.Domain.Entities;
using WorkflowEngine.Workflow.Domain.Exceptions;

namespace WorkflowEngine.Workflow.Application.UseCases.Instances;

public sealed record GetWorkflowInstancesQuery(int? ProfileId = null, string? Status = null);
public sealed record GetWorkflowInstanceByIdQuery(Guid Id);

public sealed class GetWorkflowInstancesHandler(
    IWorkflowInstanceRepository repository,
    IWorkflowProfileRepository profileRepository)
{
    public async Task<IReadOnlyList<WorkflowInstanceResponse>> HandleAsync(
        GetWorkflowInstancesQuery query,
        CancellationToken cancellationToken = default)
    {
        var instances = await repository.GetAllAsync(query.ProfileId, query.Status, cancellationToken);
        var profiles = (await profileRepository.GetAllAsync(cancellationToken))
            .ToDictionary(p => p.ProfileId, p => p.ProfileName);

        return instances
            .Select(i => i.ToDto(profiles.GetValueOrDefault(i.ProfileId)))
            .ToList();
    }
}

public sealed class GetWorkflowInstanceByIdHandler(
    IWorkflowInstanceRepository repository,
    IWorkflowProfileRepository profileRepository)
{
    public async Task<WorkflowInstanceResponse> HandleAsync(
        GetWorkflowInstanceByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var instance = await repository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new EntityNotFoundException(nameof(WorkflowInstance), query.Id);

        var profile = await profileRepository.GetByIdAsync(instance.ProfileId, cancellationToken);
        return instance.ToDto(profile?.ProfileName);
    }
}
