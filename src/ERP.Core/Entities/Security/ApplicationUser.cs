using Microsoft.AspNetCore.Identity;

namespace ERP.Core.Entities.Security;

// ASP.NET Core Identity 사용자 확장 (부서 등 추가 정보)
public class ApplicationUser : IdentityUser<Guid>
{
    public string? DepartmentName { get; set; }

    // 화면 테마 개인화 설정. ThemeCatalog.Themes에 정의된 코드값 중 하나 (예: "light", "dark", "blue", "green").
    public string ThemeName { get; set; } = "light";
}
