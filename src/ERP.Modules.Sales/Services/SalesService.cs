using ERP.Modules.Sales.Data;
using ERP.Modules.Sales.Entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Sales.Services;

// 상태를 갖지 않는 헬퍼: 호출하는 쪽(Blazor 컴포넌트)이 자신의 SalesDbContext를 넘긴다.
// (Purchase/Quality/Production 모듈과 동일한 패턴 - Blazor Server에서 컴포넌트마다
// DbContext를 따로 써야 "command already in progress" 동시성 오류를 피할 수 있다.)
public class SalesService
{
    public async Task<string> GenerateCodeAsync(SalesDbContext db, string prefix, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyyMMdd");
        var likePrefix = $"{prefix}-{today}-";

        var countToday = prefix switch
        {
            "QT" => await db.Quotes.CountAsync(q => q.Code.StartsWith(likePrefix), ct),
            "SO" => await db.SalesOrders.CountAsync(o => o.Code.StartsWith(likePrefix), ct),
            "SH" => await db.Shipments.CountAsync(s => s.Code.StartsWith(likePrefix), ct),
            "SI" => await db.SalesInvoices.CountAsync(i => i.Code.StartsWith(likePrefix), ct),
            _ => throw new ArgumentOutOfRangeException(nameof(prefix)),
        };

        return $"{likePrefix}{countToday + 1:000}";
    }

    public async Task<Quote> CreateQuoteAsync(
        SalesDbContext db,
        Guid customerPartyId,
        DateOnly quoteDate,
        DateOnly validUntilDate,
        IEnumerable<(Guid ItemId, decimal Quantity, decimal UnitPrice)> lines,
        string? note,
        CancellationToken ct = default)
    {
        var quote = new Quote
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "QT", ct),
            CustomerPartyId = customerPartyId,
            QuoteDate = quoteDate,
            ValidUntilDate = validUntilDate,
            Status = QuoteStatus.Draft,
            Note = note,
        };

        foreach (var (itemId, quantity, unitPrice) in lines)
        {
            quote.Lines.Add(new QuoteLine
            {
                Id = Guid.NewGuid(),
                QuoteId = quote.Id,
                ItemId = itemId,
                Quantity = quantity,
                UnitPrice = unitPrice,
            });
        }

        db.Quotes.Add(quote);
        await db.SaveChangesAsync(ct);
        return quote;
    }

    public async Task SetQuoteStatusAsync(SalesDbContext db, Guid quoteId, QuoteStatus newStatus, CancellationToken ct = default)
    {
        var quote = await db.Quotes.FirstAsync(q => q.Id == quoteId, ct);

        var allowed = (quote.Status, newStatus) switch
        {
            (QuoteStatus.Draft, QuoteStatus.Sent) => true,
            (QuoteStatus.Sent, QuoteStatus.Accepted) => true,
            (QuoteStatus.Sent, QuoteStatus.Rejected) => true,
            _ => false,
        };

        if (!allowed)
        {
            throw new InvalidOperationException($"{quote.Status} 상태에서는 {newStatus}(으)로 바꿀 수 없습니다.");
        }

        quote.Status = newStatus;
        await db.SaveChangesAsync(ct);
    }

    public async Task<SalesOrder> CreateSalesOrderAsync(
        SalesDbContext db,
        Guid customerPartyId,
        DateOnly orderDate,
        Guid? sourceQuoteId,
        IEnumerable<(Guid ItemId, decimal Quantity, decimal UnitPrice, Guid? SourceQuoteLineId)> lines,
        string? note,
        CancellationToken ct = default)
    {
        var order = new SalesOrder
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "SO", ct),
            CustomerPartyId = customerPartyId,
            OrderDate = orderDate,
            Status = SalesOrderStatus.Draft,
            SourceQuoteId = sourceQuoteId,
            Note = note,
        };

        foreach (var (itemId, quantity, unitPrice, sourceQuoteLineId) in lines)
        {
            order.Lines.Add(new SalesOrderLine
            {
                Id = Guid.NewGuid(),
                SalesOrderId = order.Id,
                ItemId = itemId,
                SourceQuoteLineId = sourceQuoteLineId,
                Quantity = quantity,
                UnitPrice = unitPrice,
            });
        }

        db.SalesOrders.Add(order);
        await db.SaveChangesAsync(ct);
        return order;
    }

    public async Task ConfirmSalesOrderAsync(SalesDbContext db, Guid salesOrderId, CancellationToken ct = default)
    {
        var order = await db.SalesOrders.FirstAsync(o => o.Id == salesOrderId, ct);
        if (order.Status != SalesOrderStatus.Draft)
        {
            throw new InvalidOperationException("초안 상태의 수주만 확정할 수 있습니다.");
        }

        order.Status = SalesOrderStatus.Confirmed;
        await db.SaveChangesAsync(ct);
    }

    public async Task<Shipment> CreateAndConfirmShipmentAsync(
        SalesDbContext db,
        Guid salesOrderId,
        Guid warehouseId,
        DateOnly shipmentDate,
        IEnumerable<(Guid SalesOrderLineId, Guid ItemId, decimal Quantity)> lines,
        string? note,
        CancellationToken ct = default)
    {
        var shipment = new Shipment
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "SH", ct),
            SalesOrderId = salesOrderId,
            WarehouseId = warehouseId,
            ShipmentDate = shipmentDate,
            Status = ShipmentStatus.Confirmed,
            Note = note,
        };

        foreach (var (salesOrderLineId, itemId, quantity) in lines)
        {
            shipment.Lines.Add(new ShipmentLine
            {
                Id = Guid.NewGuid(),
                ShipmentId = shipment.Id,
                SalesOrderLineId = salesOrderLineId,
                ItemId = itemId,
                Quantity = quantity,
            });
        }

        db.Shipments.Add(shipment);

        var order = await db.SalesOrders.Include(o => o.Lines).FirstAsync(o => o.Id == salesOrderId, ct);
        foreach (var (salesOrderLineId, _, quantity) in lines)
        {
            var orderLine = order.Lines.First(l => l.Id == salesOrderLineId);
            orderLine.ShippedQuantity += quantity;
        }

        order.Status = order.Lines.All(l => l.ShippedQuantity >= l.Quantity)
            ? SalesOrderStatus.Shipped
            : SalesOrderStatus.PartiallyShipped;

        await db.SaveChangesAsync(ct);
        return shipment;
    }

    public async Task<SalesInvoice> CreateSalesInvoiceAsync(
        SalesDbContext db,
        Guid salesOrderId,
        Guid shipmentId,
        decimal amount,
        string? note,
        CancellationToken ct = default)
    {
        var invoice = new SalesInvoice
        {
            Id = Guid.NewGuid(),
            Code = await GenerateCodeAsync(db, "SI", ct),
            SalesOrderId = salesOrderId,
            ShipmentId = shipmentId,
            InvoiceDate = DateOnly.FromDateTime(DateTime.Today),
            Amount = amount,
            Note = note,
        };

        db.SalesInvoices.Add(invoice);
        await db.SaveChangesAsync(ct);
        return invoice;
    }
}
