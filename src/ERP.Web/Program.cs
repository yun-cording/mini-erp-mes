using ERP.Core.Data;
using ERP.Core.Entities.Security;
using ERP.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB: PostgreSQL (무료) - docker-compose.yml의 db 서비스와 연결
builder.Services.AddDbContext<ErpDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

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
}

app.Run();
