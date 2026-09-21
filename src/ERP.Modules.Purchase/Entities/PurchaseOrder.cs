namespace ERP.Modules.Purchase.Entities;

// 발주(PO): 승인된 구매요청을 근거로 공급사에 발행
public class PurchaseOrder
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid SupplierPartyId { get; set; }
    public DateOnly OrderDate { get; set; }
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
    public Guid? SourcePurchaseRequestId { get; set; }
    public string? Note { get; set; }

    public List<PurchaseOrderLine> Lines { get; set; } = new();
}

public class PurchaseOrderLine
{
    public Guid Id { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public Guid ItemId { get; set; }
    public Guid? SourcePurchaseRequestLineId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal ReceivedQuantity { get; set; }
}

public enum PurchaseOrderStatus
{
    Draft,
    Issued,
    PartiallyReceived,
    Received,
    Closed
}
