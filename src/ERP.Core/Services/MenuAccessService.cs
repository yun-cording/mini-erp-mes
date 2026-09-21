using System.Security.Claims;
using ERP.Core.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Core.Services;

// 화면 단위 서버측 권한 재검사. NavMenu는 메뉴를 "안 보이게" 할 뿐이라 URL을 직접 입력하면
// 우회할 수 있다 - 그래서 화면이 실제로 렌더링되기 직전에 같은 RBAC 매트릭스(Menu + Role +
// RoleMenuPermission)로 다시 검사한다. Blazor Server는 컴포넌트 코드가 전부 서버에서 실행되므로
// 이 재검사 자체가 곧 "서버 측 최종 방어선"이다 (클라이언트가 우회할 수 있는 코드가 아니다).
public class MenuAccessService
{
    public async Task<bool> HasAccessAsync(ErpDbContext db, ClaimsPrincipal user, string screenRoute, CancellationToken ct = default)
    {
        var menu = await db.Menus.FirstOrDefaultAsync(m => m.ScreenRoute == screenRoute, ct);
        if (menu is null)
        {
            // 메뉴 마스터에 등록되지 않은 라우트(대시보드 등)는 로그인만 되어 있으면 허용한다.
            return true;
        }

        var userIdText = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdText, out var userId))
        {
            return false;
        }

        var roleIds = await db.AppUserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.RoleId)
            .ToListAsync(ct);

        if (roleIds.Count == 0)
        {
            return false;
        }

        return await db.RoleMenuPermissions
            .AnyAsync(p => roleIds.Contains(p.RoleId) && p.MenuId == menu.Id, ct);
    }
}
