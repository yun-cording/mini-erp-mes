namespace ERP.Modules.Sales.Entities;

// 수주: 견적 없이 바로 등록(Phase 4 MVP 범위 - 견적은 로드맵상 이번 단계 밖).
public class SalesOrder
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid CustomerPartyId { get; set; }
    public DateOnly OrderDate { get; set; }
    public SalesOrderStatus Status { get; set; } = SalesOrderStatus.Draft;
    public string? Note { get; set; }

    public List<SalesOrderLine> Lines { get; set; } = new();
}

public class SalesOrderLine
{
    public Guid Id { get; set; }
    public Guid SalesOrderId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal ShippedQuantity { get; set; }
}

public enum SalesOrderStatus
{
    Draft,
    Confirmed,
    PartiallyShipped,
    Shipped,
    Closed
}
