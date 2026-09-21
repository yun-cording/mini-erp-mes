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
        var inspectedQuantity = passedQuantity + failedQuantity;
        if (inspectedQuantity <= 0)
        {
            throw new InvalidOperationException("검사수량은 0보다 커야 합니다.");
        }

        var result = failedQuantity == 0
            ? InboundInspectionResult.Passed
            : passedQuantity == 0
                ? InboundInspectionResult.Failed
                : InboundInspectionResult.PartiallyPassed;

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
            InspectedQuantity = inspectedQuantity,
            PassedQuantity = passedQuantity,
            FailedQuantity = failedQuantity,
            Result = result,
            Note = note,
        };

        db.InboundInspections.Add(inspection);

        if (failedQuantity > 0)
        {
            db.NonconformanceReports.Add(new NonconformanceReport
            {
                Id = Guid.NewGuid(),
                Code = await GenerateCodeAsync(db, "NCR", ct),
                InboundInspectionId = inspection.Id,
                ItemId = itemId,
                Quantity = failedQuantity,
                Description = $"수입검사 불합격 (검사번호 {inspection.Code})",
                ReportedDate = inspection.InspectionDate,
                Status = NonconformanceStatus.Open,
            });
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
}
