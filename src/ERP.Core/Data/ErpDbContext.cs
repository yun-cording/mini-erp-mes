using ERP.Core.Entities.MasterData;
using ERP.Core.Entities.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERP.Core.Data;

// 공통 마스터데이터 + RBAC를 담는 DbContext.
// Phase 0 범위: 이 컨텍스트만으로 로그인/권한/기준정보가 동작해야 한다.
public class ErpDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ErpDbContext(DbContextOptions<ErpDbContext> options) : base(options)
    {
    }

    // 마스터데이터
    public DbSet<Party> Parties => Set<Party>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<BomLine> BomLines => Set<BomLine>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Process> Processes => Set<Process>();
    public DbSet<WorkCenter> WorkCenters => Set<WorkCenter>();
    public DbSet<Equipment> Equipments => Set<Equipment>();
    public DbSet<InspectionStandard> InspectionStandards => Set<InspectionStandard>();

    // 사용자별 화면 권한 관리 (RBAC)
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<Role> AppRoles => Set<Role>();
    public DbSet<RoleMenuPermission> RoleMenuPermissions => Set<RoleMenuPermission>();
    public DbSet<UserRole> AppUserRoles => Set<UserRole>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Party>().HasIndex(p => p.Code).IsUnique();
        builder.Entity<Item>().HasIndex(i => i.Code).IsUnique();
        builder.Entity<Menu>().HasIndex(m => m.Code).IsUnique();
        builder.Entity<Role>().HasIndex(r => r.Code).IsUnique();
    }
}
