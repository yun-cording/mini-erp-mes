namespace ERP.Modules.Quality.Entities;

// 부적합보고서: 어떤 검사(수입검사/공정검사/출하검사)에서든 불합격(FailedQuantity > 0)이 나오면 자동 생성된다.
// 구매/생산/영업 어느 쪽에서 왔는지는 SourceType + SourceInspectionId로 구분한다.
public class NonconformanceReport
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public InspectionSourceType SourceType { get; set; }
    public Guid SourceInspectionId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public string Description { get; set; } = default!;
    public DateOnly ReportedDate { get; set; }
    public NonconformanceStatus Status { get; set; } = NonconformanceStatus.Open;
    public string? ResolutionNote { get; set; }
}

public enum InspectionSourceType
{
    Inbound,
    Process,
    Outgoing
}

public enum NonconformanceStatus
{
    Open,
    Closed
}
