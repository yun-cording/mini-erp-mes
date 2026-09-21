using ERP.Modules.Quality.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Quality.Data;

// 품질 모듈 전용 DbContext. 검사기준(InspectionStandard)은 ErpDbContext 소유의
// 공통 마스터데이터이므로 여기서는 Guid FK로만 참조한다.
public class QualityDbContext : DbContext
{
    public QualityDbContext(DbContextOptions<QualityDbContext> options) : base(options)
    {
    }

    public DbSet<InboundInspection> InboundInspections => Set<InboundInspection>();
    public DbSet<ProcessInspection> ProcessInspections => Set<ProcessInspection>();
    public DbSet<OutgoingInspection> OutgoingInspections => Set<OutgoingInspection>();
    public DbSet<NonconformanceReport> NonconformanceReports => Set<NonconformanceReport>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<InboundInspection>()
            .HasIndex(i => i.Code).IsUnique();
        builder.Entity<InboundInspection>()
            .HasIndex(i => i.GoodsReceiptLineId);

        builder.Entity<ProcessInspection>()
            .HasIndex(i => i.Code).IsUnique();
        builder.Entity<ProcessInspection>()
            .HasIndex(i => i.ProductionResultId);

        builder.Entity<OutgoingInspection>()
            .HasIndex(i => i.Code).IsUnique();
        builder.Entity<OutgoingInspection>()
            .HasIndex(i => i.ShipmentLineId);

        builder.Entity<NonconformanceReport>()
            .HasIndex(n => n.Code).IsUnique();

        foreach (var property in builder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetColumnType("numeric(18,4)");
        }
    }
}
