namespace ERP.Core.Entities.MasterData;

// 품목: 원자재/반제품/제품 (생산·품질·구매 공용)
public class Item
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Specification { get; set; }
    public string Unit { get; set; } = default!;
    public ItemKind Kind { get; set; }
    public bool IsActive { get; set; } = true;
}

public enum ItemKind
{
    RawMaterial,
    SemiFinished,
    FinishedGood
}
