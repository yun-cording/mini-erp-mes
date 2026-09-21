using ERP.Core.Data;
using ERP.Core.Entities.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ERP.Web.Data;

// Phase 0 개발용 시드: 역할/메뉴/권한 매트릭스와 역할별 데모 계정을 만든다.
// 운영 배포 전에는 이 시더 대신 관리 화면(Phase 5 이후)으로 대체한다.
public static class RbacSeeder
{
    private const string DevPassword = "Passw0rd!";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ErpDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        if (await db.Menus.AnyAsync())
        {
            return;
        }

        var purchase = new Role { Id = Guid.NewGuid(), Code = "PURCHASE", Name = "구매담당" };
        var quality = new Role { Id = Guid.NewGuid(), Code = "QUALITY", Name = "품질담당" };
        var production = new Role { Id = Guid.NewGuid(), Code = "PRODUCTION", Name = "생산관리자" };
        var sales = new Role { Id = Guid.NewGuid(), Code = "SALES", Name = "영업담당" };
        var sysAdmin = new Role { Id = Guid.NewGuid(), Code = "SYSADMIN", Name = "시스템관리자" };
        var roles = new[] { purchase, quality, production, sales, sysAdmin };
        await db.AppRoles.AddRangeAsync(roles);

        Menu Top(string code, string name, int sort) =>
            new() { Id = Guid.NewGuid(), Code = code, Name = name, ParentMenuId = null, SortOrder = sort };

        Menu Child(Menu parent, string code, string name, string route, int sort) =>
            new() { Id = Guid.NewGuid(), Code = code, Name = name, ParentMenuId = parent.Id, ScreenRoute = route, SortOrder = sort };

        var purMenu = Top("PUR", "구매관리", 1);
        var purReq = Child(purMenu, "PUR_REQ", "구매요청", "/purchase/requests", 1);
        var purPo = Child(purMenu, "PUR_PO", "발주", "/purchase/orders", 2);
        var purGrn = Child(purMenu, "PUR_GRN", "입고", "/purchase/receipts", 3);

        var quaMenu = Top("QUA", "품질관리", 2);
        var quaInbound = Child(quaMenu, "QUA_INBOUND", "수입검사", "/quality/inbound-inspection", 1);

        var prdMenu = Top("PRD", "생산관리", 3);
        var prdPlan = Child(prdMenu, "PRD_PLAN", "생산계획", "/production/plans", 1);
        var prdWo = Child(prdMenu, "PRD_WO", "작업지시", "/production/work-orders", 2);

        var salMenu = Top("SAL", "영업관리", 4);
        var salQuote = Child(salMenu, "SAL_QUOTE", "견적", "/sales/quotes", 1);
        var salOrder = Child(salMenu, "SAL_ORDER", "수주", "/sales/orders", 2);

        var sysMenu = Top("SYS", "시스템관리", 5);
        var sysUser = Child(sysMenu, "SYS_USER", "사용자관리", "/system/users", 1);
        var sysRole = Child(sysMenu, "SYS_ROLE", "역할관리", "/system/roles", 2);

        var allMenus = new[]
        {
            purMenu, purReq, purPo, purGrn,
            quaMenu, quaInbound,
            prdMenu, prdPlan, prdWo,
            salMenu, salQuote, salOrder,
            sysMenu, sysUser, sysRole,
        };
        await db.Menus.AddRangeAsync(allMenus);

        void Grant(List<RoleMenuPermission> sink, Role role, params Menu[] menus)
        {
            foreach (var menu in menus)
            {
                sink.Add(new RoleMenuPermission { Id = Guid.NewGuid(), RoleId = role.Id, MenuId = menu.Id, Permission = PermissionType.View });
            }
        }

        var permissions = new List<RoleMenuPermission>();
        Grant(permissions, purchase, purMenu, purReq, purPo, purGrn);
        Grant(permissions, quality, quaMenu, quaInbound);
        Grant(permissions, production, prdMenu, prdPlan, prdWo);
        Grant(permissions, sales, salMenu, salQuote, salOrder);
        Grant(permissions, sysAdmin, allMenus);
        await db.RoleMenuPermissions.AddRangeAsync(permissions);

        await db.SaveChangesAsync();

        await CreateDemoUserAsync(userManager, db, "admin", "시스템관리자(데모)", sysAdmin);
        await CreateDemoUserAsync(userManager, db, "purchase", "구매담당(데모)", purchase);
        await CreateDemoUserAsync(userManager, db, "quality", "품질담당(데모)", quality);
        await CreateDemoUserAsync(userManager, db, "production", "생산관리자(데모)", production);
        await CreateDemoUserAsync(userManager, db, "sales", "영업담당(데모)", sales);

        await db.SaveChangesAsync();
    }

    private static async Task CreateDemoUserAsync(
        UserManager<ApplicationUser> userManager,
        ErpDbContext db,
        string userName,
        string departmentName,
        Role role)
    {
        var user = new ApplicationUser
        {
            UserName = userName,
            Email = $"{userName}@erp.local",
            EmailConfirmed = true,
            DepartmentName = departmentName,
        };

        var createResult = await userManager.CreateAsync(user, DevPassword);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"데모 계정 '{userName}' 생성 실패: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
        }

        await db.AppUserRoles.AddAsync(new UserRole { Id = Guid.NewGuid(), UserId = user.Id, RoleId = role.Id });
    }
}
