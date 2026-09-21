namespace ERP.Core.Entities.MasterData;

// 검사기준 (품질 모듈 핵심)
public class InspectionStandard
{
    public Guid Id { get; set; }
    public Guid ItemId { get; set; }
    public InspectionType Type { get; set; } // 수입/공정/출하
    public string InspectionItem { get; set; } = default!;
    public decimal? LowerLimit { get; set; }
    public decimal? UpperLimit { get; set; }
    public string? SamplingMethod { get; set; }
}

public enum InspectionType
{
    Incoming,
    InProcess,
    Outgoing
}
