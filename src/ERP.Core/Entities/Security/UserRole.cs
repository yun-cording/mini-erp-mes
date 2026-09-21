namespace ERP.Core.Entities.Security;

// 사용자-역할 매핑: 한 사용자가 여러 역할을 동시에 가질 수 있음
public class UserRole
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}
