using ERP.Modules.Purchase.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Purchase.Data;

// 구매 모듈 전용 DbContext. Party/Item/Warehouse 등 공통 마스터데이터는
// ErpDbContext가 소유하며, 여기서는 Guid FK로만 참조하고 탐색 속성을 두지 않는다.
public class PurchaseDbContext : DbContext
{
    public PurchaseDbContext(DbContextOptions<PurchaseDbContext> options) : base(options)
    {
    }

    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();
    public DbSet<PurchaseRequestLine> PurchaseRequestLines => Set<PurchaseRequestLine>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
    public DbSet<GoodsReceiptLine> GoodsReceiptLines => Set<GoodsReceiptLine>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<PurchaseRequest>()
            .HasIndex(r => r.Code).IsUnique();
        builder.Entity<PurchaseRequest>()
            .HasMany(r => r.Lines)
            .WithOne()
            .HasForeignKey(l => l.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<PurchaseOrder>()
            .HasIndex(o => o.Code).IsUnique();
        builder.Entity<PurchaseOrder>()
            .HasMany(o => o.Lines)
            .WithOne()
            .HasForeignKey(l => l.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<GoodsReceipt>()
            .HasIndex(g => g.Code).IsUnique();
        builder.Entity<GoodsReceipt>()
            .HasMany(g => g.Lines)
            .WithOne()
            .HasForeignKey(l => l.GoodsReceiptId)
            .OnDelete(DeleteBehavior.Cascade);

        foreach (var property in builder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetColumnType("numeric(18,4)");
        }
    }
}
