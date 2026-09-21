namespace ERP.Modules.Quality.Entities;

// 출하검사: 영업 모듈의 출고(ShipmentLine)에 대해 등록되는 검사 결과.
// InboundInspection/ProcessInspection과 동일한 구조이며, 영업 쪽 엔터티를 Guid FK로만 참조한다.
public class OutgoingInspection
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid ShipmentId { get; set; }
    public Guid ShipmentLineId { get; set; }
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
