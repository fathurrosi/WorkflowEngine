using Microsoft.EntityFrameworkCore;
using WorkflowEngine.Workflow.Application.Abstractions;
using WorkflowEngine.Workflow.Domain.Entities;
using WorkflowDbContext = WorkflowEngine.Workflow.Infrastructure.Persistence.DbContext;

namespace WorkflowEngine.Workflow.Infrastructure.Persistence.Repositories;

public sealed class WorkflowProfileRepository(WorkflowDbContext dbContext) : IWorkflowProfileRepository
{
    public async Task<WorkflowProfile?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await dbContext.WorkflowProfiles
            .Include(p => p.WorkflowSteps)
                .ThenInclude(s => s.WorkflowStepRules)
            .FirstOrDefaultAsync(p => p.ProfileId == id, cancellationToken);

    public async Task<IReadOnlyList<WorkflowProfile>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.WorkflowProfiles
            .Include(p => p.WorkflowSteps)
                .ThenInclude(s => s.WorkflowStepRules)
            .OrderByDescending(p => p.UpdatedDate ?? p.CreatedDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<int, List<WorkflowRole>>> GetRolesByStepIdsAsync(
        IEnumerable<int> stepIds,
        CancellationToken cancellationToken = default)
    {
        var ids = stepIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<int, List<WorkflowRole>>();
        }

        var roles = await dbContext.WorkflowRoles
            .Where(r => ids.Contains(r.StepId))
            .ToListAsync(cancellationToken);

        return roles
            .GroupBy(r => r.StepId)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public async Task AddRoleAsync(WorkflowRole role, CancellationToken cancellationToken = default) =>
        await dbContext.WorkflowRoles.AddAsync(role, cancellationToken);

    public async Task ClearStepsAsync(WorkflowProfile profile, CancellationToken cancellationToken = default)
    {
        var stepIds = profile.WorkflowSteps.Select(s => s.StepId).ToList();
        if (stepIds.Count == 0)
        {
            return;
        }

        var roles = await dbContext.WorkflowRoles
            .Where(r => stepIds.Contains(r.StepId))
            .ToListAsync(cancellationToken);
        if (roles.Count > 0)
        {
            dbContext.WorkflowRoles.RemoveRange(roles);
        }

        foreach (var step in profile.WorkflowSteps)
        {
            if (step.WorkflowStepRules.Count > 0)
            {
                dbContext.WorkflowStepRules.RemoveRange(step.WorkflowStepRules);
            }
        }

        dbContext.WorkflowSteps.RemoveRange(profile.WorkflowSteps);
        profile.WorkflowSteps.Clear();
    }

    public async Task AddAsync(WorkflowProfile profile, CancellationToken cancellationToken = default) =>
        await dbContext.WorkflowProfiles.AddAsync(profile, cancellationToken);

    public Task UpdateAsync(WorkflowProfile profile, CancellationToken cancellationToken = default)
    {
        if (dbContext.Entry(profile).State == EntityState.Detached)
        {
            dbContext.WorkflowProfiles.Update(profile);
        }
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(WorkflowProfile profile, CancellationToken cancellationToken = default)
    {
        await ClearStepsAsync(profile, cancellationToken);
        dbContext.WorkflowProfiles.Remove(profile);
    }
}

public sealed class WorkflowInstanceRepository(WorkflowDbContext dbContext) : IWorkflowInstanceRepository
{
    public async Task<WorkflowInstance?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.WorkflowInstances
            .Include(i => i.WorkflowTasks)
                .ThenInclude(t => t.WorkflowTaskAssignees)
            .FirstOrDefaultAsync(i => i.InstanceId == id, cancellationToken);

    public async Task<IReadOnlyList<WorkflowInstance>> GetAllAsync(
        int? profileId = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.WorkflowInstances
            .Include(i => i.WorkflowTasks)
                .ThenInclude(t => t.WorkflowTaskAssignees)
            .AsQueryable();

        if (profileId.HasValue)
        {
            query = query.Where(i => i.ProfileId == profileId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var trimmed = status.Trim();
            query = query.Where(i => i.InstanceStatus == trimmed);
        }

        return await query
            .OrderByDescending(i => i.CreatedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(WorkflowInstance instance, CancellationToken cancellationToken = default) =>
        await dbContext.WorkflowInstances.AddAsync(instance, cancellationToken);

    public Task UpdateAsync(WorkflowInstance instance, CancellationToken cancellationToken = default)
    {
        if (dbContext.Entry(instance).State == EntityState.Detached)
        {
            dbContext.WorkflowInstances.Update(instance);
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(WorkflowInstance instance, CancellationToken cancellationToken = default)
    {
        foreach (var task in instance.WorkflowTasks)
        {
            if (task.WorkflowTaskAssignees.Count > 0)
            {
                dbContext.WorkflowTaskAssignees.RemoveRange(task.WorkflowTaskAssignees);
            }
        }

        if (instance.WorkflowTasks.Count > 0)
        {
            dbContext.WorkflowTasks.RemoveRange(instance.WorkflowTasks);
        }

        dbContext.WorkflowInstances.Remove(instance);
        return Task.CompletedTask;
    }
}

public sealed class UnitOfWork(WorkflowDbContext dbContext) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
