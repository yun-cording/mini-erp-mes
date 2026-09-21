using ERP.Core.Data;
using ERP.Core.Entities.MasterData;
using Microsoft.EntityFrameworkCore;

namespace ERP.Web.Data;

// 개발/시연용 최소 마스터데이터: 공급사, 품목, 창고, 검사기준.
// 각 섹션을 독립적으로 존재 여부 확인 후 채운다 (한 섹션만 먼저 만들어진 DB에서도 나머지가 채워지도록).
public static class MasterDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ErpDbContext>();

        if (!await db.Parties.AnyAsync())
        {
            await db.Parties.AddRangeAsync(
                new Party { Id = Guid.NewGuid(), Code = "SUP-001", Name = "한빛금속(주)", Type = PartyType.Supplier, IsActive = true },
                new Party { Id = Guid.NewGuid(), Code = "SUP-002", Name = "대성전자부품", Type = PartyType.Supplier, IsActive = true });
            await db.SaveChangesAsync();
        }

        if (!await db.Parties.AnyAsync(p => p.Code == "CUS-001"))
        {
            db.Parties.Add(new Party { Id = Guid.NewGuid(), Code = "CUS-001", Name = "정밀전장(주)", Type = PartyType.Customer, IsActive = true });
            await db.SaveChangesAsync();
        }

        if (!await db.Items.AnyAsync())
        {
            await db.Items.AddRangeAsync(
                new Item { Id = Guid.NewGuid(), Code = "ITEM-001", Name = "스테인리스 원판", Unit = "EA", Kind = ItemKind.RawMaterial, IsActive = true },
                new Item { Id = Guid.NewGuid(), Code = "ITEM-002", Name = "볼트 M8x20", Unit = "EA", Kind = ItemKind.RawMaterial, IsActive = true },
                new Item { Id = Guid.NewGuid(), Code = "ITEM-003", Name = "제어보드 PCB", Unit = "EA", Kind = ItemKind.RawMaterial, IsActive = true });
            await db.SaveChangesAsync();
        }

        if (!await db.Items.AnyAsync(i => i.Code == "ITEM-100"))
        {
            db.Items.Add(new Item { Id = Guid.NewGuid(), Code = "ITEM-100", Name = "제어함 브라켓 완제품", Unit = "EA", Kind = ItemKind.FinishedGood, IsActive = true });
            await db.SaveChangesAsync();
        }

        if (!await db.Warehouses.AnyAsync())
        {
            await db.Warehouses.AddRangeAsync(
                new Warehouse { Id = Guid.NewGuid(), Code = "WH-01", Name = "본사 자재창고" });
            await db.SaveChangesAsync();
        }

        if (!await db.InspectionStandards.AnyAsync())
        {
            var itemStainlessPlate = await db.Items.FirstAsync(i => i.Code == "ITEM-001");
            var itemBolt = await db.Items.FirstAsync(i => i.Code == "ITEM-002");
            var itemPcb = await db.Items.FirstAsync(i => i.Code == "ITEM-003");

            await db.InspectionStandards.AddRangeAsync(
                new InspectionStandard
                {
                    Id = Guid.NewGuid(),
                    ItemId = itemStainlessPlate.Id,
                    Type = InspectionType.Incoming,
                    InspectionItem = "두께(mm)",
                    LowerLimit = 1.95m,
                    UpperLimit = 2.05m,
                    SamplingMethod = "KS Q ISO 2859-1 일반검사수준 II",
                },
                new InspectionStandard
                {
                    Id = Guid.NewGuid(),
                    ItemId = itemBolt.Id,
                    Type = InspectionType.Incoming,
                    InspectionItem = "외관/치수",
                    SamplingMethod = "전수검사",
                },
                new InspectionStandard
                {
                    Id = Guid.NewGuid(),
                    ItemId = itemPcb.Id,
                    Type = InspectionType.Incoming,
                    InspectionItem = "절연저항(MΩ)",
                    LowerLimit = 10m,
                    SamplingMethod = "전수검사",
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InspectionStandards.AnyAsync(s => s.Type == InspectionType.InProcess))
        {
            var itemBracket = await db.Items.FirstAsync(i => i.Code == "ITEM-100");

            db.InspectionStandards.Add(new InspectionStandard
            {
                Id = Guid.NewGuid(),
                ItemId = itemBracket.Id,
                Type = InspectionType.InProcess,
                InspectionItem = "외관/조립상태",
                SamplingMethod = "전수검사",
            });
            await db.SaveChangesAsync();
        }

        if (!await db.InspectionStandards.AnyAsync(s => s.Type == InspectionType.Outgoing))
        {
            var itemBracket = await db.Items.FirstAsync(i => i.Code == "ITEM-100");

            db.InspectionStandards.Add(new InspectionStandard
            {
                Id = Guid.NewGuid(),
                ItemId = itemBracket.Id,
                Type = InspectionType.Outgoing,
                InspectionItem = "포장/외관 최종확인",
                SamplingMethod = "전수검사",
            });
            await db.SaveChangesAsync();
        }

        if (!await db.WorkCenters.AnyAsync())
        {
            db.WorkCenters.Add(new WorkCenter { Id = Guid.NewGuid(), Code = "WC-01", Name = "조립1라인", StandardCapacity = 20m });
            await db.SaveChangesAsync();
        }

        if (!await db.Equipments.AnyAsync())
        {
            var workCenter = await db.WorkCenters.FirstAsync(w => w.Code == "WC-01");
            db.Equipments.Add(new Equipment { Id = Guid.NewGuid(), Code = "EQ-01", Name = "브라켓 조립기", WorkCenterId = workCenter.Id });
            await db.SaveChangesAsync();
        }
    }
}
