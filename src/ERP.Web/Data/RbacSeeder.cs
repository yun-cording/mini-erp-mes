using ERP.Core.Data;
using ERP.Core.Entities.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ERP.Web.Data;

// 개발용 시드: 역할/메뉴/권한 매트릭스와 역할별 데모 계정을 만든다.
// 운영 배포 전에는 이 시더 대신 관리 화면(Phase 5 이후)으로 대체한다.
//
// 각 역할/메뉴/권한/사용자를 Code(또는 UserName) 기준으로 존재 여부를 확인한 뒤 없으면 추가한다.
// 이렇게 해야 이미 Phase 0~2에서 시드된 DB에 Phase 3 이후 새 메뉴(예: 공정검사)를 추가해도
// 기존 데이터를 건드리지 않고 누락분만 채울 수 있다.
public static class RbacSeeder
{
    private const string DevPassword = "Passw0rd!";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ErpDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        var purchase = await EnsureRoleAsync(db, "PURCHASE", "구매담당");
        var quality = await EnsureRoleAsync(db, "QUALITY", "품질담당");
        var production = await EnsureRoleAsync(db, "PRODUCTION", "생산관리자");
        var sales = await EnsureRoleAsync(db, "SALES", "영업담당");
        var sysAdmin = await EnsureRoleAsync(db, "SYSADMIN", "시스템관리자");
        await db.SaveChangesAsync();

        var mstMenu = await EnsureMenuAsync(db, "MST", "기준정보관리", null, null, 0);
        var mstItem = await EnsureMenuAsync(db, "MST_ITEM", "품목관리", mstMenu.Id, "/master/items", 1);
        var mstItemStatus = await EnsureMenuAsync(db, "MST_ITEM_STATUS", "품목현황", mstMenu.Id, "/master/item-status", 2);
        var mstInvStatus = await EnsureMenuAsync(db, "MST_INV_STATUS", "재고현황", mstMenu.Id, "/master/inventory-status", 3);

        var purMenu = await EnsureMenuAsync(db, "PUR", "구매관리", null, null, 1);
        var purStatus = await EnsureMenuAsync(db, "PUR_STATUS", "구매현황", purMenu.Id, "/purchase/status", 1);
        var purReq = await EnsureMenuAsync(db, "PUR_REQ", "구매요청", purMenu.Id, "/purchase/requests", 2);
        var purPo = await EnsureMenuAsync(db, "PUR_PO", "발주", purMenu.Id, "/purchase/orders", 3);
        var purGrn = await EnsureMenuAsync(db, "PUR_GRN", "입고", purMenu.Id, "/purchase/receipts", 4);

        var quaMenu = await EnsureMenuAsync(db, "QUA", "품질관리", null, null, 2);
        var quaStatus = await EnsureMenuAsync(db, "QUA_STATUS", "품질현황", quaMenu.Id, "/quality/status", 1);
        var quaInbound = await EnsureMenuAsync(db, "QUA_INBOUND", "수입검사", quaMenu.Id, "/quality/inbound-inspection", 2);
        var quaProcess = await EnsureMenuAsync(db, "QUA_PROCESS", "공정검사", quaMenu.Id, "/quality/process-inspection", 3);
        var quaOutgoing = await EnsureMenuAsync(db, "QUA_OUTGOING", "출하검사", quaMenu.Id, "/quality/outgoing-inspection", 4);

        var prdMenu = await EnsureMenuAsync(db, "PRD", "생산관리", null, null, 3);
        var prdStatus = await EnsureMenuAsync(db, "PRD_STATUS", "생산현황", prdMenu.Id, "/production/status", 1);
        var prdBomStatus = await EnsureMenuAsync(db, "PRD_BOM_STATUS", "BOM현황", prdMenu.Id, "/production/bom-status", 2);
        var prdPlan = await EnsureMenuAsync(db, "PRD_PLAN", "BOM/생산계획", prdMenu.Id, "/production/plans", 3);
        var prdWo = await EnsureMenuAsync(db, "PRD_WO", "작업지시", prdMenu.Id, "/production/work-orders", 4);
        var prdOee = await EnsureMenuAsync(db, "PRD_OEE", "설비가동/OEE", prdMenu.Id, "/production/equipment-oee", 5);

        var salMenu = await EnsureMenuAsync(db, "SAL", "영업관리", null, null, 4);
        var salStatus = await EnsureMenuAsync(db, "SAL_STATUS", "영업현황", salMenu.Id, "/sales/status", 1);
        var salQuote = await EnsureMenuAsync(db, "SAL_QUOTE", "견적", salMenu.Id, "/sales/quotes", 2);
        var salOrder = await EnsureMenuAsync(db, "SAL_ORDER", "수주", salMenu.Id, "/sales/orders", 3);
        var salShip = await EnsureMenuAsync(db, "SAL_SHIP", "출고", salMenu.Id, "/sales/shipments", 4);
        var salInvoice = await EnsureMenuAsync(db, "SAL_INVOICE", "매출", salMenu.Id, "/sales/invoices", 5);

        var sysMenu = await EnsureMenuAsync(db, "SYS", "시스템관리", null, null, 5);
        var sysUser = await EnsureMenuAsync(db, "SYS_USER", "사용자관리", sysMenu.Id, "/system/users", 1);
        var sysRole = await EnsureMenuAsync(db, "SYS_ROLE", "역할관리", sysMenu.Id, "/system/roles", 2);
        await db.SaveChangesAsync();

        var allMenus = new[]
        {
            mstMenu, mstItem, mstItemStatus, mstInvStatus,
            purMenu, purStatus, purReq, purPo, purGrn,
            quaMenu, quaStatus, quaInbound, quaProcess, quaOutgoing,
            prdMenu, prdStatus, prdBomStatus, prdPlan, prdWo, prdOee,
            salMenu, salStatus, salQuote, salOrder, salShip, salInvoice,
            sysMenu, sysUser, sysRole,
        };

        await EnsurePermissionsAsync(db, purchase, mstMenu, mstItem, mstItemStatus, mstInvStatus, purMenu, purStatus, purReq, purPo, purGrn);
        await EnsurePermissionsAsync(db, quality, mstMenu, mstItem, mstItemStatus, mstInvStatus, quaMenu, quaStatus, quaInbound, quaProcess, quaOutgoing);
        await EnsurePermissionsAsync(db, production, mstMenu, mstItem, mstItemStatus, mstInvStatus, prdMenu, prdStatus, prdBomStatus, prdPlan, prdWo, prdOee);
        await EnsurePermissionsAsync(db, sales, mstMenu, mstItem, mstItemStatus, mstInvStatus, salMenu, salStatus, salQuote, salOrder, salShip, salInvoice);
        await EnsurePermissionsAsync(db, sysAdmin, allMenus);
        await db.SaveChangesAsync();

        await EnsureDemoUserAsync(userManager, db, "admin", "시스템관리자(데모)", sysAdmin);
        await EnsureDemoUserAsync(userManager, db, "purchase", "구매담당(데모)", purchase);
        await EnsureDemoUserAsync(userManager, db, "quality", "품질담당(데모)", quality);
        await EnsureDemoUserAsync(userManager, db, "production", "생산관리자(데모)", production);
        await EnsureDemoUserAsync(userManager, db, "sales", "영업담당(데모)", sales);

        await db.SaveChangesAsync();
    }

    private static async Task<Role> EnsureRoleAsync(ErpDbContext db, string code, string name)
    {
        var existing = await db.AppRoles.FirstOrDefaultAsync(r => r.Code == code);
        if (existing is not null)
        {
            return existing;
        }

        var role = new Role { Id = Guid.NewGuid(), Code = code, Name = name };
        db.AppRoles.Add(role);
        return role;
    }

    private static async Task<Menu> EnsureMenuAsync(ErpDbContext db, string code, string name, Guid? parentMenuId, string? screenRoute, int sortOrder)
    {
        var existing = await db.Menus.FirstOrDefaultAsync(m => m.Code == code);
        if (existing is not null)
        {
            return existing;
        }

        var menu = new Menu
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            ParentMenuId = parentMenuId,
            ScreenRoute = screenRoute,
            SortOrder = sortOrder,
        };
        db.Menus.Add(menu);
        return menu;
    }

    private static async Task EnsurePermissionsAsync(ErpDbContext db, Role role, params Menu[] menus)
    {
        foreach (var menu in menus)
        {
            var exists = await db.RoleMenuPermissions
                .AnyAsync(p => p.RoleId == role.Id && p.MenuId == menu.Id && p.Permission == PermissionType.View);
            if (!exists)
            {
                db.RoleMenuPermissions.Add(new RoleMenuPermission { Id = Guid.NewGuid(), RoleId = role.Id, MenuId = menu.Id, Permission = PermissionType.View });
            }
        }
    }

    private static async Task EnsureDemoUserAsync(
        UserManager<ApplicationUser> userManager,
        ErpDbContext db,
        string userName,
        string departmentName,
        Role role)
    {
        var user = await userManager.FindByNameAsync(userName);
        if (user is null)
        {
            user = new ApplicationUser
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
        }

        var hasRole = await db.AppUserRoles.AnyAsync(ur => ur.UserId == user.Id && ur.RoleId == role.Id);
        if (!hasRole)
        {
            db.AppUserRoles.Add(new UserRole { Id = Guid.NewGuid(), UserId = user.Id, RoleId = role.Id });
        }
    }
}
