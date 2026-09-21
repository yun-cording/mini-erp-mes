namespace ERP.Core.Entities.MasterData;

// BOM/라우팅: 상위품목-하위품목 구성 (생산 모듈 핵심)
public class BomLine
{
    public Guid Id { get; set; }
    public Guid ParentItemId { get; set; }
    public Guid ComponentItemId { get; set; }
    public decimal Quantity { get; set; }
    public int SequenceNo { get; set; }
    public string? ProcessCode { get; set; }
    public int Version { get; set; } = 1;
}
