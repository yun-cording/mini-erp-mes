namespace ERP.Core.Entities.MasterData;

// 창고/재고 위치 (구매·생산·영업 공용)
public class Warehouse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}

public class Location
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public string Code { get; set; } = default!;
}

public enum StockStatus
{
    Normal,
    Defective,
    Hold
}
