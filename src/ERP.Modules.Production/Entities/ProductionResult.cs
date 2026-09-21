namespace ERP.Modules.Production.Entities;

// 생산실적: 작업지시에 대해 신고된 산출수량. 품질 모듈의 공정검사가 확정해야
// 양품/불량 수량이 확정되고 작업지시 완료수량에 반영된다 (구매 모듈의 GRN + 수입검사 패턴과 동일).
public class ProductionResult
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid WorkOrderId { get; set; }
    public Guid ItemId { get; set; }
    public DateOnly ResultDate { get; set; }
    public decimal ReportedQuantity { get; set; }
    public decimal GoodQuantity { get; set; }
    public decimal DefectQuantity { get; set; }
    public ProductionResultStatus Status { get; set; } = ProductionResultStatus.Draft;
    public string? Note { get; set; }
}

public enum ProductionResultStatus
{
    Draft,
    Confirmed
}
