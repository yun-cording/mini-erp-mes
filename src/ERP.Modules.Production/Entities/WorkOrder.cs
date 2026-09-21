namespace ERP.Modules.Production.Entities;

// 작업지시: BOM을 전개해 자재소요(WorkOrderMaterialLine)를 만든 뒤 생산실적으로 완료수량을 채워간다.
public class WorkOrder
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid ItemId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public decimal CompletedQuantity { get; set; }
    public DateOnly PlannedStartDate { get; set; }
    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Draft;
    public int BomVersion { get; set; }
    public string? Note { get; set; }

    public List<WorkOrderMaterialLine> MaterialLines { get; set; } = new();
}

public class WorkOrderMaterialLine
{
    public Guid Id { get; set; }
    public Guid WorkOrderId { get; set; }
    public Guid ComponentItemId { get; set; }
    public decimal RequiredQuantity { get; set; }
    public decimal IssuedQuantity { get; set; }
}

public enum WorkOrderStatus
{
    Draft,
    Released,
    Completed
}
