using ERP.Modules.Purchase.Data;
using ERP.Modules.Purchase.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Purchase.Services;

// 구매요청 -> 발주 -> 입고로 이어지는 상태 전이를 한 곳에서 관리한다.
// 상태를 갖지 않는다: 호출하는 쪽(Blazor 컴포넌트 등)이 자신의 DbContext 인스턴스를 넘긴다.
// (Blazor Server에서는 컴포넌트마다 DbContext를 따로 만들어 써야 동시성 오류를 피할 수 있다.)
public class PurchaseService
{
    public async Task<string> GenerateCodeAsync(PurchaseDbContext db, string prefix, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyyMMdd");
        var likePrefix = $"{prefix}-{today}-";

        var countToday = prefix switch
        {
            "PR" => await db.PurchaseRequests.CountAsync(r => r.Code.StartsWith(likePrefix), ct),
            "PO" => await db.PurchaseOrders.CountAsync(o => o.Code.StartsWith(likePrefix), ct),
            "GR" => await db.GoodsReceipts.CountAsync(g => g.Code.StartsWith(likePrefix), ct),
            _ => throw new ArgumentOutOfRangeException(nameof(prefix)),
        };

        return $"{likePrefix}{countToday + 1:000}";
    }

    public async Task ApproveRequestAsync(PurchaseDbContext db, Guid requestId, CancellationToken ct = default)
    {
        var request = await db.PurchaseRequests.FirstAsync(r => r.Id == requestId, ct);
        if (request.Status != PurchaseRequestStatus.Draft)
        {
            throw new InvalidOperationException("초안 상태의 구매요청만 승인할 수 있습니다.");
        }

        request.Status = PurchaseRequestStatus.Approved;
        await db.SaveChangesAsync(ct);
    }

    public async Task IssueOrderAsync(PurchaseDbContext db, Guid orderId, CancellationToken ct = default)
    {
        var order = await db.PurchaseOrders.FirstAsync(o => o.Id == orderId, ct);
        if (order.Status != PurchaseOrderStatus.Draft)
        {
            throw new InvalidOperationException("초안 상태의 발주만 발행할 수 있습니다.");
        }

        order.Status = PurchaseOrderStatus.Issued;
        await db.SaveChangesAsync(ct);
    }

    public async Task ConfirmGoodsReceiptAsync(PurchaseDbContext db, Guid goodsReceiptId, CancellationToken ct = default)
    {
        var receipt = await db.GoodsReceipts
            .Include(g => g.Lines)
            .FirstAsync(g => g.Id == goodsReceiptId, ct);

        if (receipt.Status != GoodsReceiptStatus.Draft)
        {
            throw new InvalidOperationException("초안 상태의 입고만 확정할 수 있습니다.");
        }

        var order = await db.PurchaseOrders
            .Include(o => o.Lines)
            .FirstAsync(o => o.Id == receipt.PurchaseOrderId, ct);

        foreach (var receiptLine in receipt.Lines)
        {
            var orderLine = order.Lines.First(l => l.Id == receiptLine.PurchaseOrderLineId);
            orderLine.ReceivedQuantity += receiptLine.Quantity;
        }

        order.Status = order.Lines.All(l => l.ReceivedQuantity >= l.Quantity)
            ? PurchaseOrderStatus.Received
            : PurchaseOrderStatus.PartiallyReceived;

        receipt.Status = GoodsReceiptStatus.Confirmed;

        await db.SaveChangesAsync(ct);
    }
}
