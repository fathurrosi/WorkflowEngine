using System.Net.Http.Json;
using frontend.mvc.Models;

namespace frontend.mvc.Services;

public static class ApiHttpExtensions
{
    public static async Task<T?> ReadApiDataAsync<T>(this HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(body)
                    ? $"API request failed with status {(int)response.StatusCode}"
                    : body);
        }

        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
        {
            return default;
        }

        var wrapped = await response.Content.ReadFromJsonAsync<ApiResponse<T>>();
        return wrapped is not null ? wrapped.Data : default;
    }

    public static async Task<bool> CheckHealthAsync(this HttpClient http)
    {
        try
        {
            using var res = await http.GetAsync("/health");
            return res.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}

public sealed class WorkflowApiClient(HttpClient http)
{
    public Task<bool> IsHealthyAsync() => http.CheckHealthAsync();

    public async Task<List<WorkflowProfileVm>> GetProfilesAsync()
    {
        using var res = await http.GetAsync("/api/v1/workflows");
        return await res.ReadApiDataAsync<List<WorkflowProfileVm>>() ?? [];
    }

    public async Task<WorkflowProfileVm?> GetProfileByIdAsync(int id)
    {
        using var res = await http.GetAsync($"/api/v1/workflows/{id}");
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        return await res.ReadApiDataAsync<WorkflowProfileVm>();
    }

    public async Task<WorkflowProfileVm?> CreateProfileAsync(object payload)
    {
        using var res = await http.PostAsJsonAsync("/api/v1/workflows", payload);
        return await res.ReadApiDataAsync<WorkflowProfileVm>();
    }

    public async Task DeleteProfileAsync(int id)
    {
        using var res = await http.DeleteAsync($"/api/v1/workflows/{id}");
        await res.ReadApiDataAsync<object>();
    }

    public async Task<List<WorkflowInstanceVm>> GetInstancesAsync()
    {
        using var res = await http.GetAsync("/api/v1/instances");
        return await res.ReadApiDataAsync<List<WorkflowInstanceVm>>() ?? [];
    }

    public async Task<WorkflowInstanceVm?> GetInstanceByIdAsync(Guid id)
    {
        using var res = await http.GetAsync($"/api/v1/instances/{id}");
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        return await res.ReadApiDataAsync<WorkflowInstanceVm>();
    }

    public async Task<WorkflowInstanceVm?> StartInstanceAsync(int profileId, string refObject, string refId, string actor)
    {
        using var res = await http.PostAsJsonAsync("/api/v1/instances", new
        {
            profileId,
            refObject,
            refId,
            actor
        });
        return await res.ReadApiDataAsync<WorkflowInstanceVm>();
    }

    public async Task<WorkflowInstanceVm?> AdvanceInstanceAsync(Guid id, Guid? taskId, int? ruleId, string? outcome, string actor, string? comment)
    {
        using var res = await http.PostAsJsonAsync($"/api/v1/instances/{id}/advance", new
        {
            taskId,
            ruleId,
            outcome,
            actor,
            comment
        });
        return await res.ReadApiDataAsync<WorkflowInstanceVm>();
    }

    public async Task DeleteInstanceAsync(Guid id)
    {
        using var res = await http.DeleteAsync($"/api/v1/instances/{id}");
        await res.ReadApiDataAsync<object>();
    }
}

public sealed class UserManagementApiClient(HttpClient http)
{
    public Task<bool> IsHealthyAsync() => http.CheckHealthAsync();

    public async Task<List<UserVm>> GetUsersAsync()
    {
        using var res = await http.GetAsync("/api/v1/users");
        return await res.ReadApiDataAsync<List<UserVm>>() ?? [];
    }

    public async Task<UserVm?> GetUserByIdAsync(long id)
    {
        using var res = await http.GetAsync($"/api/v1/users/{id}");
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        return await res.ReadApiDataAsync<UserVm>();
    }

    public async Task<UserVm?> CreateUserAsync(UserVm user)
    {
        using var res = await http.PostAsJsonAsync("/api/v1/users", user);
        return await res.ReadApiDataAsync<UserVm>();
    }

    public async Task<UserVm?> UpdateUserAsync(long id, UserVm user)
    {
        using var res = await http.PutAsJsonAsync($"/api/v1/users/{id}", user);
        return await res.ReadApiDataAsync<UserVm>();
    }

    public async Task DeleteUserAsync(long id)
    {
        using var res = await http.DeleteAsync($"/api/v1/users/{id}");
        await res.ReadApiDataAsync<object>();
    }

    public async Task<List<ApplicationVm>> GetApplicationsAsync()
    {
        using var res = await http.GetAsync("/api/v1/applications");
        return await res.ReadApiDataAsync<List<ApplicationVm>>() ?? [];
    }

    public async Task<ApplicationVm?> CreateApplicationAsync(ApplicationVm app)
    {
        using var res = await http.PostAsJsonAsync("/api/v1/applications", app);
        return await res.ReadApiDataAsync<ApplicationVm>();
    }

    public async Task<List<RoleVm>> GetRolesAsync()
    {
        using var res = await http.GetAsync("/api/v1/roles");
        return await res.ReadApiDataAsync<List<RoleVm>>() ?? [];
    }

    public async Task<RoleVm?> CreateRoleAsync(RoleVm role)
    {
        using var res = await http.PostAsJsonAsync("/api/v1/roles", role);
        return await res.ReadApiDataAsync<RoleVm>();
    }

    public async Task<List<MenuVm>> GetMenusAsync()
    {
        using var res = await http.GetAsync("/api/v1/menus");
        return await res.ReadApiDataAsync<List<MenuVm>>() ?? [];
    }
}

