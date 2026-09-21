using ERP.Modules.Sales.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Sales.Data;

// 영업 모듈 전용 DbContext. Party/Item/Warehouse 등 공통 마스터데이터는
// ErpDbContext 소유이므로 여기서는 Guid FK로만 참조한다.
public class SalesDbContext : DbContext
{
    public SalesDbContext(DbContextOptions<SalesDbContext> options) : base(options)
    {
    }

    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<QuoteLine> QuoteLines => Set<QuoteLine>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderLine> SalesOrderLines => Set<SalesOrderLine>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ShipmentLine> ShipmentLines => Set<ShipmentLine>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Quote>()
            .HasIndex(q => q.Code).IsUnique();
        builder.Entity<Quote>()
            .HasMany(q => q.Lines)
            .WithOne()
            .HasForeignKey(l => l.QuoteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<SalesOrder>()
            .HasIndex(o => o.Code).IsUnique();
        builder.Entity<SalesOrder>()
            .HasMany(o => o.Lines)
            .WithOne()
            .HasForeignKey(l => l.SalesOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Shipment>()
            .HasIndex(s => s.Code).IsUnique();
        builder.Entity<Shipment>()
            .HasMany(s => s.Lines)
            .WithOne()
            .HasForeignKey(l => l.ShipmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<SalesInvoice>()
            .HasIndex(i => i.Code).IsUnique();

        foreach (var property in builder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetColumnType("numeric(18,4)");
        }
    }
}
