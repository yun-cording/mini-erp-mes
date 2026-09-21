using ERP.Core.Data;
using ERP.Core.Entities.Security;
using Microsoft.EntityFrameworkCore;

namespace ERP.Core.Services;

// 사용자관리/역할관리 화면(Phase 6)이 쓰는 RBAC 관리 헬퍼.
// 지금까지는 RbacSeeder로만 역할/메뉴권한/사용자-역할을 만들었는데, 이제 관리자가
// 화면에서 직접 바꿀 수 있게 한다. 상태를 갖지 않으며 호출하는 쪽의 ErpDbContext를 받는다
// (다른 모듈 서비스들과 동일한 패턴).
public class RbacAdminService
{
    public async Task<Role> CreateRoleAsync(ErpDbContext db, string code, string name, CancellationToken ct = default)
    {
        if (await db.AppRoles.AnyAsync(r => r.Code == code, ct))
        {
            throw new InvalidOperationException($"이미 존재하는 역할 코드입니다: {code}");
        }

        var role = new Role { Id = Guid.NewGuid(), Code = code, Name = name };
        db.AppRoles.Add(role);
        await db.SaveChangesAsync(ct);
        return role;
    }

    public async Task SetUserRoleAsync(ErpDbContext db, Guid userId, Guid roleId, bool enabled, CancellationToken ct = default)
    {
        var existing = await db.AppUserRoles.FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, ct);

        if (enabled && existing is null)
        {
            db.AppUserRoles.Add(new UserRole { Id = Guid.NewGuid(), UserId = userId, RoleId = roleId });
        }
        else if (!enabled && existing is not null)
        {
            db.AppUserRoles.Remove(existing);
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task SetRoleMenuPermissionAsync(ErpDbContext db, Guid roleId, Guid menuId, bool enabled, CancellationToken ct = default)
    {
        var existing = await db.RoleMenuPermissions
            .FirstOrDefaultAsync(p => p.RoleId == roleId && p.MenuId == menuId && p.Permission == PermissionType.View, ct);

        if (enabled && existing is null)
        {
            db.RoleMenuPermissions.Add(new RoleMenuPermission { Id = Guid.NewGuid(), RoleId = roleId, MenuId = menuId, Permission = PermissionType.View });
        }
        else if (!enabled && existing is not null)
        {
            db.RoleMenuPermissions.Remove(existing);
        }

        await db.SaveChangesAsync(ct);
    }
}
