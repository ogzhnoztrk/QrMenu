using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Configuration;
using QM.Core.Models;
using QM.Core.Services;

var builder = WebApplication.CreateBuilder(args);
HttpServiceConfig.ip = builder.Configuration["ApiConfig:ip"];
HttpServiceConfig.port = int.Parse(builder.Configuration["ApiConfig:port"]);
HttpServiceConfig.usessl = bool.Parse(builder.Configuration["ApiConfig:usessl"]);
HttpService._apiLinkGenerate(HttpServiceConfig.ip, HttpServiceConfig.usessl, HttpServiceConfig.port);
HttpServiceConfig._UrlGenerate(HttpServiceConfig.ip, HttpServiceConfig.port, HttpServiceConfig.usessl);

// Add services to the container.
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services
.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/pages/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;

    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.MaxAge = TimeSpan.FromHours(6);
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
