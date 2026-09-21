namespace ERP.Modules.Purchase.Entities;

// 구매요청: 발주 이전 단계의 사내 요청
public class PurchaseRequest
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public DateOnly RequestDate { get; set; }
    public string RequestedBy { get; set; } = default!;
    public PurchaseRequestStatus Status { get; set; } = PurchaseRequestStatus.Draft;
    public string? Note { get; set; }

    public List<PurchaseRequestLine> Lines { get; set; } = new();
}

public class PurchaseRequestLine
{
    public Guid Id { get; set; }
    public Guid PurchaseRequestId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public DateOnly? RequiredDate { get; set; }
    public string? Note { get; set; }
}

public enum PurchaseRequestStatus
{
    Draft,
    Approved,
    Rejected
}
