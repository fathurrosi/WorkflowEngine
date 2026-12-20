using UserManagement.Application.DTOs;

namespace UserManagement.Application.Abstractions.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<UserDto> CreateAsync(UserDto dto, CancellationToken cancellationToken = default);
    Task<UserDto?> UpdateAsync(long id, UserDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);
}

public interface ICrudService<TEntity, TDto>
    where TEntity : class
    where TDto : class
{
    Task<IReadOnlyList<TDto>> GetAllAsync();
    Task<TDto?> GetByIdAsync(long id);
    Task<TDto> CreateAsync(TDto dto);
    Task<TDto?> UpdateAsync(long id, TDto dto);
    Task<bool> DeleteAsync(long id);
}

