namespace UserManagement.Domain.Entities;

public class Application
{
    public long Id { get; set; }
    public string ApplicationCode { get; set; } = string.Empty;
    public string ApplicationName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? BaseUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual ICollection<ApplicationClient> ApplicationClients { get; set; } = new List<ApplicationClient>();
    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();
    public virtual ICollection<UserApplication> UserApplications { get; set; } = new List<UserApplication>();
}

public class ApplicationClient
{
    public long Id { get; set; }
    public long ApplicationId { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public string? ClientSecretHash { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientType { get; set; } = string.Empty;
    public string? AllowedGrantTypes { get; set; }
    public bool IsConfidential { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public virtual Application? Application { get; set; }
}

