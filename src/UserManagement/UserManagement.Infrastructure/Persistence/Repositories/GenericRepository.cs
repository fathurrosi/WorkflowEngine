using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Abstractions.Repositories;

namespace UserManagement.Infrastructure.Persistence.Repositories;

public class GenericRepository<TEntity>(UserManagementDbContext context) : IGenericRepository<TEntity>
    where TEntity : class
{
    public async Task<TEntity> AddAsync(TEntity entity)
    {
        var entry = await context.Set<TEntity>().AddAsync(entity);
        await context.SaveChangesAsync();
        return entry.Entity;
    }

    public async Task<TEntity?> Find(Expression<Func<TEntity, bool>> predicate) =>
        await context.Set<TEntity>().FirstOrDefaultAsync(predicate);

    public async Task<TEntity?> FindNoTracking(Expression<Func<TEntity, bool>> predicate) =>
        await context.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(predicate);

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        context.Set<TEntity>().Update(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate) =>
        await context.Set<TEntity>().AsNoTracking().Where(predicate).ToListAsync();

    public async Task<List<TEntity>> GetListAsync() =>
        await context.Set<TEntity>().AsNoTracking().ToListAsync();

    public async Task<int> Remove(TEntity entity)
    {
        if (context.Entry(entity).State == EntityState.Detached)
        {
            context.Set<TEntity>().Attach(entity);
        }

        context.Set<TEntity>().Remove(entity);
        return await context.SaveChangesAsync();
    }

    public IQueryable<TEntity> Query() => context.Set<TEntity>().AsQueryable();
}

public sealed class UnitOfWork(UserManagementDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}

