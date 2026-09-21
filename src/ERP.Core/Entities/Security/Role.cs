namespace ERP.Core.Entities.Security;

// 역할 마스터 (예: 구매담당, 생산관리자, 품질담당, 영업담당, 시스템관리자)
public class Role
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}
