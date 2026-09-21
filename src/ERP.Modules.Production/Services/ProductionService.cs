using ERP.Modules.Production.Data;
using ERP.Modules.Production.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Production.Services;

// 상태를 갖지 않는 헬퍼: 호출하는 쪽(Blazor 컴포넌트)이 자신의 ProductionDbContext를 넘긴다.
// BOM(ErpDbContext 소유)을 읽어 자재 소요를 계산하는 것은 Blazor 페이지 쪽 책임으로 두고,
// 이 서비스는 그 결과(materialLines)만 받아 생산 모듈 자체 데이터만 다룬다.
public class ProductionService
{
    public async Task<string> GenerateCodeAsync(ProductionDbContext db, string prefix, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyyMMdd");
        var likePrefix = $"{prefix}-{today}-";

        var countToday = prefix switch
        {
            "WO" => await db.WorkOrders.CountAsync(w => w.Code.StartsWith(likePrefix), ct),
            "PRR" => await db.ProductionResults.CountAsync(r => r.Code.StartsWith(likePrefix), ct),
            "EQL" => await db.EquipmentRunLogs.CountAsync(r => r.Code.StartsWith(likePrefix), ct),
            _ => throw new ArgumentOutOfRangeException(nameof(prefix)),
        };

        return $"{likePrefix}{countToday + 1:000}";
    }

    public async Task<WorkOrder> CreateWorkOrderAsync(
        ProductionDbContext db,
        Guid itemId,
        decimal plannedQuantity,
        DateOnly plannedStartDate,
        int bomVersion,
        IEnumerable<(Guid ComponentItemId, decimal RequiredQuantity)> materialLines,
        string? note,
        CancellationToken ct = default)
    {
        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "WO", ct),
            ItemId = itemId,
            PlannedQuantity = plannedQuantity,
            PlannedStartDate = plannedStartDate,
            Status = WorkOrderStatus.Draft,
            BomVersion = bomVersion,
            Note = note,
        };

        foreach (var (componentItemId, requiredQuantity) in materialLines)
        {
            workOrder.MaterialLines.Add(new WorkOrderMaterialLine
            {
                Id = Guid.NewGuid(),
                WorkOrderId = workOrder.Id,
                ComponentItemId = componentItemId,
                RequiredQuantity = requiredQuantity,
            });
        }

        db.WorkOrders.Add(workOrder);
        await db.SaveChangesAsync(ct);
        return workOrder;
    }

    public async Task IssueAllMaterialsAsync(ProductionDbContext db, Guid workOrderId, CancellationToken ct = default)
    {
        var workOrder = await db.WorkOrders
            .Include(w => w.MaterialLines)
            .FirstAsync(w => w.Id == workOrderId, ct);

        if (workOrder.Status != WorkOrderStatus.Draft)
        {
            throw new InvalidOperationException("초안 상태의 작업지시만 자재를 투입할 수 있습니다.");
        }

        foreach (var line in workOrder.MaterialLines)
        {
            line.IssuedQuantity = line.RequiredQuantity;
        }

        workOrder.Status = WorkOrderStatus.Released;
        await db.SaveChangesAsync(ct);
    }

    public async Task<ProductionResult> RegisterProductionResultAsync(
        ProductionDbContext db,
        Guid workOrderId,
        Guid itemId,
        decimal reportedQuantity,
        string? note,
        CancellationToken ct = default)
    {
        var result = new ProductionResult
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "PRR", ct),
            WorkOrderId = workOrderId,
            ItemId = itemId,
            ResultDate = DateOnly.FromDateTime(DateTime.Today),
            ReportedQuantity = reportedQuantity,
            Status = ProductionResultStatus.Draft,
            Note = note,
        };

        db.ProductionResults.Add(result);
        await db.SaveChangesAsync(ct);
        return result;
    }

    public async Task ConfirmProductionResultAsync(
        ProductionDbContext db,
        Guid productionResultId,
        decimal goodQuantity,
        decimal defectQuantity,
        CancellationToken ct = default)
    {
        var result = await db.ProductionResults.FirstAsync(r => r.Id == productionResultId, ct);
        if (result.Status != ProductionResultStatus.Draft)
        {
            throw new InvalidOperationException("초안 상태의 생산실적만 확정할 수 있습니다.");
        }

        result.GoodQuantity = goodQuantity;
        result.DefectQuantity = defectQuantity;
        result.Status = ProductionResultStatus.Confirmed;

        var workOrder = await db.WorkOrders.FirstAsync(w => w.Id == result.WorkOrderId, ct);
        workOrder.CompletedQuantity += goodQuantity;
        if (workOrder.CompletedQuantity >= workOrder.PlannedQuantity)
        {
            workOrder.Status = WorkOrderStatus.Completed;
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<EquipmentRunLog> RegisterEquipmentRunLogAsync(
        ProductionDbContext db,
        Guid equipmentId,
        DateOnly logDate,
        decimal plannedMinutes,
        decimal downtimeMinutes,
        decimal producedQuantity,
        decimal goodQuantity,
        string? note,
        CancellationToken ct = default)
    {
        var log = new EquipmentRunLog
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "EQL", ct),
            EquipmentId = equipmentId,
            LogDate = logDate,
            PlannedMinutes = plannedMinutes,
            DowntimeMinutes = downtimeMinutes,
            ProducedQuantity = producedQuantity,
            GoodQuantity = goodQuantity,
            Note = note,
        };

        db.EquipmentRunLogs.Add(log);
        await db.SaveChangesAsync(ct);
        return log;
    }
}
