namespace ERP.Modules.Quality.Entities;

// 공정검사: 생산 모듈의 생산실적(ProductionResult)에 대해 등록되는 검사 결과.
// InboundInspection과 동일한 구조이며, 구매 대신 생산 쪽 엔터티를 Guid FK로 참조한다.
public class ProcessInspection
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid WorkOrderId { get; set; }
    public Guid ProductionResultId { get; set; }
    public Guid ItemId { get; set; }
    public Guid? InspectionStandardId { get; set; }
    public DateOnly InspectionDate { get; set; }
    public string InspectorName { get; set; } = default!;
    public decimal InspectedQuantity { get; set; }
    public decimal PassedQuantity { get; set; }
    public decimal FailedQuantity { get; set; }
    public InspectionResult Result { get; set; }
    public string? Note { get; set; }
}
