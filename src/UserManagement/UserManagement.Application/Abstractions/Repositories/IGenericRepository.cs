using System.Linq.Expressions;

namespace UserManagement.Application.Abstractions.Repositories;

public interface IGenericRepository<TEntity> where TEntity : class
{
    Task<TEntity> AddAsync(TEntity entity);
    Task<TEntity?> Find(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity?> FindNoTracking(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity> UpdateAsync(TEntity entity);
    Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate);
    Task<List<TEntity>> GetListAsync();
    Task<int> Remove(TEntity entity);
    IQueryable<TEntity> Query();
}

