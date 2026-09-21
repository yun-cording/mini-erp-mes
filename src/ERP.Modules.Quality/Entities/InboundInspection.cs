namespace ERP.Modules.Quality.Entities;

// 수입검사: 구매 모듈의 입고(GoodsReceiptLine)에 대해 등록되는 검사 결과.
// 품질은 별도 모듈이 아니라 구매/생산/영업 흐름에 개입하는 게이트이므로,
// 여기서는 구매 모듈 엔터티를 참조 탐색 없이 Guid FK로만 가리킨다.
public class InboundInspection
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid GoodsReceiptId { get; set; }
    public Guid GoodsReceiptLineId { get; set; }
    public Guid ItemId { get; set; }
    public Guid? InspectionStandardId { get; set; }
    public DateOnly InspectionDate { get; set; }
    public string InspectorName { get; set; } = default!;
    public decimal InspectedQuantity { get; set; }
    public decimal PassedQuantity { get; set; }
    public decimal FailedQuantity { get; set; }
    public InboundInspectionResult Result { get; set; }
    public string? Note { get; set; }
}

public enum InboundInspectionResult
{
    Passed,
    Failed,
    PartiallyPassed
}
