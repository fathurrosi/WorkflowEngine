using Workflow.Application.Abstractions;
using Workflow.Application.DTOs;
using Workflow.Domain.Entities;
using Workflow.Domain.Exceptions;

namespace Workflow.Application.UseCases.Instances;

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
