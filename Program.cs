using Exer4.Models;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication("MyCookieAuth").AddCookie("MyCookieAuth", options =>
{
    options.Cookie.Name = "Exer4Cookie";
    options.LoginPath = "/Account/Login"; // Đường dẫn khi chưa đăng nhập
    options.AccessDeniedPath = "/AccessDenied";
});
builder.Services.AddDbContext<SaleDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("Exer4ConnectionStrings" )));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
