namespace ERP.Modules.Purchase.Entities;

// 입고(GRN): 발주 대비 실제 입고 처리. 확정 시 발주 라인의 입고수량을 갱신한다.
public class GoodsReceipt
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid PurchaseOrderId { get; set; }
    public Guid WarehouseId { get; set; }
    public DateOnly ReceiptDate { get; set; }
    public GoodsReceiptStatus Status { get; set; } = GoodsReceiptStatus.Draft;
    public string? Note { get; set; }

    public List<GoodsReceiptLine> Lines { get; set; } = new();
}

public class GoodsReceiptLine
{
    public Guid Id { get; set; }
    public Guid GoodsReceiptId { get; set; }
    public Guid PurchaseOrderLineId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
}

public enum GoodsReceiptStatus
{
    Draft,
    Confirmed
}
