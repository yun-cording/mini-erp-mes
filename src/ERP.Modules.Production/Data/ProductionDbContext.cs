using ERP.Modules.Production.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Production.Data;

// 생산 모듈 전용 DbContext. Item/BomLine 등 공통 마스터데이터는 ErpDbContext 소유이므로
// 여기서는 Guid FK로만 참조하고 탐색 속성을 두지 않는다.
public class ProductionDbContext : DbContext
{
    public ProductionDbContext(DbContextOptions<ProductionDbContext> options) : base(options)
    {
    }

    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<WorkOrderMaterialLine> WorkOrderMaterialLines => Set<WorkOrderMaterialLine>();
    public DbSet<ProductionResult> ProductionResults => Set<ProductionResult>();
    public DbSet<EquipmentRunLog> EquipmentRunLogs => Set<EquipmentRunLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<WorkOrder>()
            .HasIndex(w => w.Code).IsUnique();
        builder.Entity<WorkOrder>()
            .HasMany(w => w.MaterialLines)
            .WithOne()
            .HasForeignKey(l => l.WorkOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProductionResult>()
            .HasIndex(r => r.Code).IsUnique();

        builder.Entity<EquipmentRunLog>()
            .HasIndex(r => r.Code).IsUnique();
        builder.Entity<EquipmentRunLog>()
            .HasIndex(r => r.EquipmentId);

        foreach (var property in builder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetColumnType("numeric(18,4)");
        }
    }
}
