using ERP.Modules.Quality.Data;
using ERP.Modules.Quality.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Quality.Services;

// 상태를 갖지 않는 헬퍼: 호출하는 쪽(Blazor 컴포넌트)이 자신의 QualityDbContext를 넘긴다.
// (Blazor Server에서 컴포넌트마다 DbContext를 따로 써야 동시성 오류를 피할 수 있다. Phase 1의 PurchaseService와 동일한 패턴.)
public class QualityService
{
    public async Task<string> GenerateCodeAsync(QualityDbContext db, string prefix, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyyMMdd");
        var likePrefix = $"{prefix}-{today}-";

        var countToday = prefix switch
        {
            "QI" => await db.InboundInspections.CountAsync(i => i.Code.StartsWith(likePrefix), ct),
            "QP" => await db.ProcessInspections.CountAsync(i => i.Code.StartsWith(likePrefix), ct),
            "QO" => await db.OutgoingInspections.CountAsync(i => i.Code.StartsWith(likePrefix), ct),
            "NCR" => await db.NonconformanceReports.CountAsync(n => n.Code.StartsWith(likePrefix), ct),
            _ => throw new ArgumentOutOfRangeException(nameof(prefix)),
        };

        return $"{likePrefix}{countToday + 1:000}";
    }

    public async Task<InboundInspection> RegisterInboundInspectionAsync(
        QualityDbContext db,
        Guid goodsReceiptId,
        Guid goodsReceiptLineId,
        Guid itemId,
        Guid? inspectionStandardId,
        string inspectorName,
        decimal passedQuantity,
        decimal failedQuantity,
        string? note,
        CancellationToken ct = default)
    {
        var inspection = new InboundInspection
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "QI", ct),
            GoodsReceiptId = goodsReceiptId,
            GoodsReceiptLineId = goodsReceiptLineId,
            ItemId = itemId,
            InspectionStandardId = inspectionStandardId,
            InspectionDate = DateOnly.FromDateTime(DateTime.Today),
            InspectorName = inspectorName,
            InspectedQuantity = ValidateQuantities(passedQuantity, failedQuantity),
            PassedQuantity = passedQuantity,
            FailedQuantity = failedQuantity,
            Result = DetermineResult(passedQuantity, failedQuantity),
            Note = note,
        };

        db.InboundInspections.Add(inspection);

        if (failedQuantity > 0)
        {
            await AddNonconformanceAsync(db, InspectionSourceType.Inbound, inspection.Id, inspection.Code, "수입검사", itemId, failedQuantity, inspection.InspectionDate, ct);
        }

        await db.SaveChangesAsync(ct);
        return inspection;
    }

    public async Task<ProcessInspection> RegisterProcessInspectionAsync(
        QualityDbContext db,
        Guid workOrderId,
        Guid productionResultId,
        Guid itemId,
        Guid? inspectionStandardId,
        string inspectorName,
        decimal passedQuantity,
        decimal failedQuantity,
        string? note,
        CancellationToken ct = default)
    {
        var inspection = new ProcessInspection
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "QP", ct),
            WorkOrderId = workOrderId,
            ProductionResultId = productionResultId,
            ItemId = itemId,
            InspectionStandardId = inspectionStandardId,
            InspectionDate = DateOnly.FromDateTime(DateTime.Today),
            InspectorName = inspectorName,
            InspectedQuantity = ValidateQuantities(passedQuantity, failedQuantity),
            PassedQuantity = passedQuantity,
            FailedQuantity = failedQuantity,
            Result = DetermineResult(passedQuantity, failedQuantity),
            Note = note,
        };

        db.ProcessInspections.Add(inspection);

        if (failedQuantity > 0)
        {
            await AddNonconformanceAsync(db, InspectionSourceType.Process, inspection.Id, inspection.Code, "공정검사", itemId, failedQuantity, inspection.InspectionDate, ct);
        }

        await db.SaveChangesAsync(ct);
        return inspection;
    }

    public async Task<OutgoingInspection> RegisterOutgoingInspectionAsync(
        QualityDbContext db,
        Guid shipmentId,
        Guid shipmentLineId,
        Guid itemId,
        Guid? inspectionStandardId,
        string inspectorName,
        decimal passedQuantity,
        decimal failedQuantity,
        string? note,
        CancellationToken ct = default)
    {
        var inspection = new OutgoingInspection
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "QO", ct),
            ShipmentId = shipmentId,
            ShipmentLineId = shipmentLineId,
            ItemId = itemId,
            InspectionStandardId = inspectionStandardId,
            InspectionDate = DateOnly.FromDateTime(DateTime.Today),
            InspectorName = inspectorName,
            InspectedQuantity = ValidateQuantities(passedQuantity, failedQuantity),
            PassedQuantity = passedQuantity,
            FailedQuantity = failedQuantity,
            Result = DetermineResult(passedQuantity, failedQuantity),
            Note = note,
        };

        db.OutgoingInspections.Add(inspection);

        if (failedQuantity > 0)
        {
            await AddNonconformanceAsync(db, InspectionSourceType.Outgoing, inspection.Id, inspection.Code, "출하검사", itemId, failedQuantity, inspection.InspectionDate, ct);
        }

        await db.SaveChangesAsync(ct);
        return inspection;
    }

    public async Task CloseNonconformanceAsync(QualityDbContext db, Guid nonconformanceReportId, string? resolutionNote, CancellationToken ct = default)
    {
        var report = await db.NonconformanceReports.FirstAsync(n => n.Id == nonconformanceReportId, ct);
        if (report.Status != NonconformanceStatus.Open)
        {
            throw new InvalidOperationException("열려 있는 부적합보고서만 종결할 수 있습니다.");
        }

        report.Status = NonconformanceStatus.Closed;
        report.ResolutionNote = resolutionNote;
        await db.SaveChangesAsync(ct);
    }

    private static decimal ValidateQuantities(decimal passedQuantity, decimal failedQuantity)
    {
        var inspectedQuantity = passedQuantity + failedQuantity;
        if (inspectedQuantity <= 0)
        {
            throw new InvalidOperationException("검사수량은 0보다 커야 합니다.");
        }

        return inspectedQuantity;
    }

    private static InspectionResult DetermineResult(decimal passedQuantity, decimal failedQuantity) => failedQuantity == 0
        ? InspectionResult.Passed
        : passedQuantity == 0
            ? InspectionResult.Failed
            : InspectionResult.PartiallyPassed;

    private async Task AddNonconformanceAsync(
        QualityDbContext db,
        InspectionSourceType sourceType,
        Guid sourceInspectionId,
        string inspectionCode,
        string inspectionLabel,
        Guid itemId,
        decimal failedQuantity,
        DateOnly reportedDate,
        CancellationToken ct)
    {
        db.NonconformanceReports.Add(new NonconformanceReport
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "NCR", ct),
            SourceType = sourceType,
            SourceInspectionId = sourceInspectionId,
            ItemId = itemId,
            Quantity = failedQuantity,
            Description = $"{inspectionLabel} 불합격 (검사번호 {inspectionCode})",
            ReportedDate = reportedDate,
            Status = NonconformanceStatus.Open,
        });
    }
}
