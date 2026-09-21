namespace ERP.Core.Entities.Security;

// 역할-메뉴-권한 매핑: 역할마다 각 메뉴에서 어떤 동작이 가능한지
public class RoleMenuPermission
{
    public Guid Id { get; set; }
    public Guid RoleId { get; set; }
    public Guid MenuId { get; set; }
    public PermissionType Permission { get; set; }
}
