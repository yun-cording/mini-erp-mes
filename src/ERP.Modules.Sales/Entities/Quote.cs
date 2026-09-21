namespace ERP.Modules.Sales.Entities;

// 견적: 수주 이전 단계. 수락된 견적은 수주 등록 시 "원본 견적"으로 선택해 라인을 그대로 가져올 수 있다
// (구매 모듈의 구매요청 -> 발주 패턴과 동일).
public class Quote
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid CustomerPartyId { get; set; }
    public DateOnly QuoteDate { get; set; }
    public DateOnly ValidUntilDate { get; set; }
    public QuoteStatus Status { get; set; } = QuoteStatus.Draft;
    public string? Note { get; set; }

    public List<QuoteLine> Lines { get; set; } = new();
}

public class QuoteLine
{
    public Guid Id { get; set; }
    public Guid QuoteId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public enum QuoteStatus
{
    Draft,
    Sent,
    Accepted,
    Rejected
}
