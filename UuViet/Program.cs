using System.Net;

using DuringTest;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

using UuViet;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IBreadcrumbService, BreadcrumbService>();
builder.Services.AddScoped<BreadcrumbFilter>();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<BreadcrumbFilter>();
}).AddRazorRuntimeCompilation();
//    builder.Services.AddControllers()
//.AddJsonOptions(options =>
//{
//    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
//});
//builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
// Lấy chuỗi kết nối từ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");

// Đăng ký DbContext với PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddScoped<IRedisService, RedisService>();

//builder.WebHost.ConfigureKestrel(options =>
//{
//    options.ListenAnyIP(5104); // HTTP
//    options.ListenAnyIP(7202, listenOptions => listenOptions.UseHttps()); // HTTPS
//});


//builder.WebHost.ConfigureKestrel((context, options) =>
//{
//    var certPath = Path.Combine(builder.Environment.WebRootPath, "certi", "certificate.pfx");
//    var certPassword = "daotaolaixe";

//    options.Listen(IPAddress.Any, 443, listenOptions =>
//    {
//        listenOptions.UseHttps(certPath, certPassword);
//    });
//});
//builder.WebHost.ConfigureKestrel((context, options) =>
//{
//    options.ListenAnyIP(80); // hoặc port nào bạn muốn
//});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(180); // Thời gian timeout session
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/admin/Login";  // Đường dẫn trang đăng nhập
       // options.AccessDeniedPath = "/Account/AccessDenied"; // Trang bị từ chối truy cập
    });

builder.Services.AddAuthorization();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.UseAuthorization();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");
//pattern: "{controller=Home}/{action=Index}/{id?}");
//app.Use(async (context, next) =>
//{
//    if (context.Request.Path == "/")
//    {
//        context.Response.Redirect("/admin/Login/index");
//        return;
//    }
//    await next();
//});

//app.MapControllerRoute(
//name: "admin",
//pattern: "admin/{controller=Login}/{action=Index}",
//defaults: new { area = "Admin" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}");

app.MapControllerRoute(
    name: "admin",
    pattern: "admin/{controller=Login}/{action=Index}",
    defaults: new { area = "Admin" });

app.Run();

