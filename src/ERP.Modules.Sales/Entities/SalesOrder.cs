namespace ERP.Modules.Sales.Entities;

// 수주: 수락된 견적을 선택하면 라인을 그대로 가져오거나(원본 견적), 견적 없이 바로 등록할 수도 있다.
public class SalesOrder
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid CustomerPartyId { get; set; }
    public DateOnly OrderDate { get; set; }
    public SalesOrderStatus Status { get; set; } = SalesOrderStatus.Draft;
    public Guid? SourceQuoteId { get; set; }
    public string? Note { get; set; }

    public List<SalesOrderLine> Lines { get; set; } = new();
}

public class SalesOrderLine
{
    public Guid Id { get; set; }
    public Guid SalesOrderId { get; set; }
    public Guid ItemId { get; set; }
    public Guid? SourceQuoteLineId { get; set; }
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
