namespace UserManagement.Domain.Entities;

public class Menu
{
    public long Id { get; set; }
    public long ApplicationId { get; set; }
    public long? ParentId { get; set; }
    public string MenuCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Route { get; set; }
    public string? Icon { get; set; }
    public string? CssClass { get; set; }
    public string? GroupTitle { get; set; }
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual Application? Application { get; set; }
    public virtual Menu? Parent { get; set; }
    public virtual ICollection<Menu> Children { get; set; } = new List<Menu>();
    public virtual ICollection<MenuPermission> MenuPermissions { get; set; } = new List<MenuPermission>();
}

public class MenuPermission
{
    public long Id { get; set; }
    public long MenuId { get; set; }
    public long PermissionId { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual Menu? Menu { get; set; }
    public virtual Permission? Permission { get; set; }
}

