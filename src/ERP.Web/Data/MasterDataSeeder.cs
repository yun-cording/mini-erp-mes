using ERP.Core.Data;
using ERP.Core.Entities.MasterData;
using Microsoft.EntityFrameworkCore;

namespace ERP.Web.Data;

// Phase 1 개발/시연용 최소 마스터데이터: 공급사, 품목, 창고.
public static class MasterDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ErpDbContext>();

        if (await db.Parties.AnyAsync())
        {
            return;
        }

        await db.Parties.AddRangeAsync(
            new Party { Id = Guid.NewGuid(), Code = "SUP-001", Name = "한빛금속(주)", Type = PartyType.Supplier, IsActive = true },
            new Party { Id = Guid.NewGuid(), Code = "SUP-002", Name = "대성전자부품", Type = PartyType.Supplier, IsActive = true });

        await db.Items.AddRangeAsync(
            new Item { Id = Guid.NewGuid(), Code = "ITEM-001", Name = "스테인리스 원판", Unit = "EA", Kind = ItemKind.RawMaterial, IsActive = true },
            new Item { Id = Guid.NewGuid(), Code = "ITEM-002", Name = "볼트 M8x20", Unit = "EA", Kind = ItemKind.RawMaterial, IsActive = true },
            new Item { Id = Guid.NewGuid(), Code = "ITEM-003", Name = "제어보드 PCB", Unit = "EA", Kind = ItemKind.RawMaterial, IsActive = true });

        await db.Warehouses.AddRangeAsync(
            new Warehouse { Id = Guid.NewGuid(), Code = "WH-01", Name = "본사 자재창고" });

        await db.SaveChangesAsync();
    }
}
