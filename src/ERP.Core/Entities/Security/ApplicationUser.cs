using Microsoft.AspNetCore.Identity;

namespace ERP.Core.Entities.Security;

// ASP.NET Core Identity 사용자 확장 (부서 등 추가 정보)
public class ApplicationUser : IdentityUser<Guid>
{
    public string? DepartmentName { get; set; }
}
