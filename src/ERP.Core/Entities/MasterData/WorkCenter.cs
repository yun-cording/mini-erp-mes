namespace ERP.Core.Entities.MasterData;

// 공정/작업장/설비 (생산·품질 공용)
public class Process
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}

public class WorkCenter
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public decimal StandardCapacity { get; set; }
}

public class Equipment
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public Guid WorkCenterId { get; set; }
}
