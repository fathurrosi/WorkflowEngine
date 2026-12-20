using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Persistence;

public class UserManagementDbContext(DbContextOptions<UserManagementDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Domain.Entities.Application> Applications => Set<Domain.Entities.Application>();
    public DbSet<ApplicationClient> ApplicationClients => Set<ApplicationClient>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<MenuPermission> MenuPermissions => Set<MenuPermission>();
    public DbSet<UserApplication> UserApplications => Set<UserApplication>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ExternalLogin> ExternalLogins => Set<ExternalLogin>();
    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Username).IsRequired().HasMaxLength(100);
            e.Property(x => x.NormalizedUsername).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(255);
            e.Property(x => x.NormalizedEmail).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<Domain.Entities.Application>(e =>
        {
            e.ToTable("Applications");
            e.HasKey(x => x.Id);
            e.Property(x => x.ApplicationCode).IsRequired().HasMaxLength(100);
            e.Property(x => x.ApplicationName).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<ApplicationClient>(e =>
        {
            e.ToTable("ApplicationClients");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Application).WithMany(a => a.ApplicationClients).HasForeignKey(x => x.ApplicationId);
        });

        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("Roles");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Application).WithMany(a => a.Roles).HasForeignKey(x => x.ApplicationId);
        });

        modelBuilder.Entity<Permission>(e =>
        {
            e.ToTable("Permissions");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Application).WithMany(a => a.Permissions).HasForeignKey(x => x.ApplicationId);
        });

        modelBuilder.Entity<RolePermission>(e =>
        {
            e.ToTable("RolePermissions");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Role).WithMany(r => r.RolePermissions).HasForeignKey(x => x.RoleId);
            e.HasOne(x => x.Permission).WithMany(p => p.RolePermissions).HasForeignKey(x => x.PermissionId);
        });

        modelBuilder.Entity<Menu>(e =>
        {
            e.ToTable("Menus");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Application).WithMany(a => a.Menus).HasForeignKey(x => x.ApplicationId);
            e.HasOne(x => x.Parent).WithMany(m => m.Children).HasForeignKey(x => x.ParentId);
        });

        modelBuilder.Entity<MenuPermission>(e =>
        {
            e.ToTable("MenuPermissions");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Menu).WithMany(m => m.MenuPermissions).HasForeignKey(x => x.MenuId);
            e.HasOne(x => x.Permission).WithMany(p => p.MenuPermissions).HasForeignKey(x => x.PermissionId);
        });

        modelBuilder.Entity<UserApplication>(e =>
        {
            e.ToTable("UserApplications");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.UserApplications).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Application).WithMany(a => a.UserApplications).HasForeignKey(x => x.ApplicationId);
        });

        modelBuilder.Entity<UserRole>(e =>
        {
            e.ToTable("UserRoles");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.UserApplication).WithMany(ua => ua.UserRoles).HasForeignKey(x => x.UserApplicationId);
            e.HasOne(x => x.Role).WithMany(r => r.UserRoles).HasForeignKey(x => x.RoleId);
        });

        modelBuilder.Entity<UserSession>(e =>
        {
            e.ToTable("UserSessions");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.UserSessions).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("RefreshTokens");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.UserSession).WithMany(s => s.RefreshTokens).HasForeignKey(x => x.UserSessionId);
        });

        modelBuilder.Entity<ExternalLogin>(e =>
        {
            e.ToTable("ExternalLogins");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.ExternalLogins).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<EmailVerificationToken>(e =>
        {
            e.ToTable("EmailVerificationTokens");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.EmailVerificationTokens).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<PasswordResetToken>(e =>
        {
            e.ToTable("PasswordResetTokens");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.PasswordResetTokens).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("AuditLogs");
            e.HasKey(x => x.Id);
        });
    }
}

