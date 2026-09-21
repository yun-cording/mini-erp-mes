using ERP.Core.Data;
using ERP.Core.Entities.Security;
using ERP.Core.Services;
using ERP.Modules.Purchase.Data;
using ERP.Modules.Purchase.Services;
using ERP.Modules.Quality.Data;
using ERP.Modules.Quality.Services;
using ERP.Modules.Production.Data;
using ERP.Modules.Production.Services;
using ERP.Modules.Sales.Data;
using ERP.Modules.Sales.Services;
using ERP.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB: PostgreSQL (무료) - docker-compose.yml의 db 서비스와 연결
// 모듈러 모놀리식: 물리 DB는 하나(erp)이고, 모듈별로 DbContext를 분리해 마이그레이션/스키마를 독립적으로 관리한다.
//
// Blazor Server는 한 서킷 안의 여러 컴포넌트(레이아웃의 NavMenu + 페이지 본문 등)가 동시에
// 초기화되므로, 같은 DbContext 인스턴스를 공유하면 "A command is already in progress" 오류가 난다.
// 그래서 컴포넌트에는 스코프 인스턴스 대신 IDbContextFactory로 각자 짧게 사는 인스턴스를 만들어 쓰게 한다.
// (Identity는 스코프 DbContext가 필요하므로 ErpDbContext만 AddDbContext도 함께 등록한다.)
builder.Services.AddDbContextFactory<ErpDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddDbContext<ErpDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// 화면 단위 서버측 권한 재검사 (MainLayout에서 사용). RBAC 매트릭스는 Menu/Role/RoleMenuPermission
// (ErpDbContext 소유)만 보므로 모듈 DbContext와 무관하게 여기 한 번만 등록하면 된다.
builder.Services.AddScoped<MenuAccessService>();
builder.Services.AddScoped<RbacAdminService>();

builder.Services.AddDbContextFactory<PurchaseDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<PurchaseService>();

builder.Services.AddDbContextFactory<QualityDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<QualityService>();

builder.Services.AddDbContextFactory<ProductionDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<ProductionService>();

builder.Services.AddDbContextFactory<SalesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<SalesService>();

// 인증: ASP.NET Core Identity (무료) - 사용자별 화면 권한 관리의 기반
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ErpDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

// Blazor 컴포넌트(<AuthorizeView>, [Authorize])에서 쓰는 인가 서비스.
// 화면/메뉴 권한은 Menu + Role + RoleMenuPermission 매트릭스(RbacSeeder, NavMenu 참고)로 검사한다.
builder.Services.AddAuthorizationCore();

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapRazorPages();
app.MapFallbackToPage("/_Host");

using (var scope = app.Services.CreateScope())
{
    await RbacSeeder.SeedAsync(scope.ServiceProvider);
    await MasterDataSeeder.SeedAsync(scope.ServiceProvider);

    var purchaseDbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<PurchaseDbContext>>();
    await using var purchaseDb = await purchaseDbFactory.CreateDbContextAsync();
    await purchaseDb.Database.MigrateAsync();

    var qualityDbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<QualityDbContext>>();
    await using var qualityDb = await qualityDbFactory.CreateDbContextAsync();
    await qualityDb.Database.MigrateAsync();

    var productionDbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ProductionDbContext>>();
    await using var productionDb = await productionDbFactory.CreateDbContextAsync();
    await productionDb.Database.MigrateAsync();

    var salesDbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<SalesDbContext>>();
    await using var salesDb = await salesDbFactory.CreateDbContextAsync();
    await salesDb.Database.MigrateAsync();
}

app.Run();
