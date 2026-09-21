namespace ERP.Modules.Quality.Entities;

// 부적합보고서: 검사에서 불합격(FailedQuantity > 0)이 나오면 자동 생성된다.
public class NonconformanceReport
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid InboundInspectionId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public string Description { get; set; } = default!;
    public DateOnly ReportedDate { get; set; }
    public NonconformanceStatus Status { get; set; } = NonconformanceStatus.Open;
    public string? ResolutionNote { get; set; }
}

public enum NonconformanceStatus
{
    Open,
    Closed
}
