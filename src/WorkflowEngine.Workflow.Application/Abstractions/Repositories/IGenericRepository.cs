using System.Linq.Expressions;

namespace WorkflowEngine.Workflow.Application.Abstractions.Repositories;

public sealed class DataTableRequest
{
    public int Draw { get; set; }
    public int Start { get; set; }
    public int Length { get; set; } = 10;
    public string? SearchValue { get; set; }
    public string? SortColumn { get; set; }
    public string? SortDirection { get; set; }
    public Dictionary<string, string>? ColumnFilters { get; set; }
}

public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Data { get; }
    public int TotalRecords { get; }
    public int FilteredRecords { get; }
    public int Draw { get; }

    public PagedResult(IReadOnlyList<T> data, int totalRecords, int filteredRecords, DataTableRequest request)
    {
        Data = data;
        TotalRecords = totalRecords;
        FilteredRecords = filteredRecords;
        Draw = request.Draw;
    }
}

public interface IGenericRepository<TEntity> where TEntity : class
{
    Task<TEntity> AddAsync(TEntity entity);
    Task<TEntity?> Find(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity?> FindNoTracking(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity> UpdateAsync(TEntity entity);
    //Task<PagedResult<TEntity>> GetPagedAsync(DataTableRequest request);
    //Task<PagedResult<TEntity>> GetPagedAsync(Expression<Func<TEntity, bool>> predicate, DataTableRequest request);
    //Task<PagedResult<TEntity>> GetPagedAsync(DataTableRequest request, bool enableColumnSearch);
    //Task<PagedResult<TEntity>> GetPagedFromQueryAsync(IQueryable<TEntity> query, DataTableRequest model);
    Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate);
    Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate);
    Task<List<TEntity>> GetListAsync();
    Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity?> GetFirstOrDefaultAsync();
    Task<TEntity?> GetFirstOrDefaultAsync<TOrderKey>(Expression<Func<TEntity, TOrderKey>> orderBy, bool descending = false);
    Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities);
    Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);
    Task<int> RemoveRangeAsync(List<TEntity> entities);
    Task<int> Remove(TEntity entity);
    IQueryable<TEntity> Query();
    IQueryable<TEntity> GetQueryable(Expression<Func<TEntity, bool>>? predicate = null);
    Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters);
}

