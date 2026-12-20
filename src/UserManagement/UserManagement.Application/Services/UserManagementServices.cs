using System.Security.Cryptography;
using System.Text;
using MapsterMapper;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Abstractions.Repositories;
using UserManagement.Application.Abstractions.Services;
using UserManagement.Application.DTOs;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Services;

public sealed class UserService(
    IGenericRepository<User> repository,
    IMapper mapper,
    IDateTimeProvider clock) : IUserService
{
    public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await repository.GetListAsync(u => !u.IsDeleted);
        return mapper.Map<List<UserDto>>(users);
    }

    public async Task<UserDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await repository.FindNoTracking(u => u.Id == id && !u.IsDeleted);
        return user is null ? null : mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> CreateAsync(UserDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Email))
        {
            throw new ArgumentException("Username and Email are required.");
        }

        var now = clock.UtcNow;
        var entity = mapper.Map<User>(dto);
        entity.Id = 0;
        entity.Username = dto.Username.Trim();
        entity.NormalizedUsername = entity.Username.ToUpperInvariant();
        entity.Email = dto.Email.Trim();
        entity.NormalizedEmail = entity.Email.ToUpperInvariant();
        entity.SecurityStamp = Guid.NewGuid().ToString("N");
        entity.ConcurrencyStamp = Guid.NewGuid().ToString("N");
        entity.CreatedAt = now;
        entity.UpdatedAt = now;
        entity.IsDeleted = false;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            entity.PasswordHash = HashPassword(dto.Password);
            entity.PasswordChangedAt = now;
        }

        var created = await repository.AddAsync(entity);
        return mapper.Map<UserDto>(created);
    }

    public async Task<UserDto?> UpdateAsync(long id, UserDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await repository.Find(u => u.Id == id && !u.IsDeleted);
        if (existing is null) return null;

        var now = clock.UtcNow;
        existing.Username = dto.Username.Trim();
        existing.NormalizedUsername = existing.Username.ToUpperInvariant();
        existing.Email = dto.Email.Trim();
        existing.NormalizedEmail = existing.Email.ToUpperInvariant();
        existing.FullName = dto.FullName;
        existing.PhoneNumber = dto.PhoneNumber;
        existing.EmailConfirmed = dto.EmailConfirmed;
        existing.PhoneNumberConfirmed = dto.PhoneNumberConfirmed;
        existing.IsActive = dto.IsActive;
        existing.UpdatedBy = dto.UpdatedBy;
        existing.UpdatedAt = now;
        existing.ConcurrencyStamp = Guid.NewGuid().ToString("N");

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            existing.PasswordHash = HashPassword(dto.Password);
            existing.PasswordChangedAt = now;
        }

        var updated = await repository.UpdateAsync(existing);
        return mapper.Map<UserDto>(updated);
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var existing = await repository.Find(u => u.Id == id && !u.IsDeleted);
        if (existing is null) return false;

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.UpdatedAt = clock.UtcNow;
        await repository.UpdateAsync(existing);
        return true;
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}

public sealed class CrudService<TEntity, TDto>(
    IGenericRepository<TEntity> repository,
    IMapper mapper,
    IDateTimeProvider clock) : ICrudService<TEntity, TDto>
    where TEntity : class
    where TDto : class
{
    public async Task<IReadOnlyList<TDto>> GetAllAsync()
    {
        var items = await repository.GetListAsync();
        return mapper.Map<List<TDto>>(items);
    }

    public async Task<TDto?> GetByIdAsync(long id)
    {
        var entity = await repository.FindNoTracking(BuildIdPredicate(id));
        return entity is null ? null : mapper.Map<TDto>(entity);
    }

    public async Task<TDto> CreateAsync(TDto dto)
    {
        var entity = mapper.Map<TEntity>(dto);
        SetPropertyIfExists(entity, "Id", 0L);
        SetPropertyIfExists(entity, "CreatedAt", clock.UtcNow);
        SetPropertyIfExists(entity, "UpdatedAt", clock.UtcNow);

        var created = await repository.AddAsync(entity);
        return mapper.Map<TDto>(created);
    }

    public async Task<TDto?> UpdateAsync(long id, TDto dto)
    {
        var existing = await repository.Find(BuildIdPredicate(id));
        if (existing is null) return null;

        mapper.Map(dto, existing);
        SetPropertyIfExists(existing, "Id", id);
        SetPropertyIfExists(existing, "UpdatedAt", clock.UtcNow);

        var updated = await repository.UpdateAsync(existing);
        return mapper.Map<TDto>(updated);
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var existing = await repository.Find(BuildIdPredicate(id));
        if (existing is null) return false;

        await repository.Remove(existing);
        return true;
    }

    private static System.Linq.Expressions.Expression<Func<TEntity, bool>> BuildIdPredicate(long id)
    {
        var param = System.Linq.Expressions.Expression.Parameter(typeof(TEntity), "e");
        var prop = System.Linq.Expressions.Expression.Property(param, "Id");
        var value = System.Linq.Expressions.Expression.Constant(id);
        var body = System.Linq.Expressions.Expression.Equal(prop, value);
        return System.Linq.Expressions.Expression.Lambda<Func<TEntity, bool>>(body, param);
    }

    private static void SetPropertyIfExists(object target, string propertyName, object? value)
    {
        var prop = target.GetType().GetProperty(propertyName);
        if (prop is not null && prop.CanWrite)
        {
            prop.SetValue(target, value);
        }
    }
}

