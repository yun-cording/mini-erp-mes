namespace ERP.Modules.Production.Entities;

// 설비가동이력: OEE(설비종합효율) 계산의 원천 데이터.
// Equipment/WorkCenter는 ErpDbContext 소유 공통 마스터데이터이므로 Guid FK로만 참조한다.
public class EquipmentRunLog
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public Guid EquipmentId { get; set; }
    public DateOnly LogDate { get; set; }
    public decimal PlannedMinutes { get; set; }
    public decimal DowntimeMinutes { get; set; }
    public decimal ProducedQuantity { get; set; }
    public decimal GoodQuantity { get; set; }
    public string? Note { get; set; }
}
