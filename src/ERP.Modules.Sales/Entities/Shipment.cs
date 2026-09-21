namespace ERP.Modules.Sales.Entities;

// 출고: 확정된 수주에 대해 포장/출고 준비된 수량을 신고한다. 품질의 출하검사가 확정해야
// 수주 라인의 출고수량에 반영된다 (구매 GRN+수입검사, 생산실적+공정검사와 동일한 게이트 패턴).
public class Shipment
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid SalesOrderId { get; set; }
    public Guid WarehouseId { get; set; }
    public DateOnly ShipmentDate { get; set; }
    public ShipmentStatus Status { get; set; } = ShipmentStatus.Draft;
    public string? Note { get; set; }

    public List<ShipmentLine> Lines { get; set; } = new();
}

public class ShipmentLine
{
    public Guid Id { get; set; }
    public Guid ShipmentId { get; set; }
    public Guid SalesOrderLineId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
}

public enum ShipmentStatus
{
    Draft,
    Confirmed
}
