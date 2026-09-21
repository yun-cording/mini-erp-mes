namespace ERP.Modules.Sales.Entities;

// 매출전표: 확정된 출고 건에 대해 발행한다. 세금계산서 연동 등은 Phase 5 고도화 범위.
public class SalesInvoice
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid SalesOrderId { get; set; }
    public Guid ShipmentId { get; set; }
    public DateOnly InvoiceDate { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }
}
