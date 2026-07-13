using Newtonsoft.Json;
using QM.Core.Helpers;
using QM.Core.Models;
using QM.Core.Services;
using QM.Menu1.Models;
using QM.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//Constants.CompanyId =  builder.Configuration["CompanyId"]!;

HttpServiceConfig.ip = builder.Configuration["ApiConfig:ip"];
HttpServiceConfig.port = int.Parse(builder.Configuration["ApiConfig:port"]);
HttpServiceConfig.usessl = bool.Parse(builder.Configuration["ApiConfig:usessl"]);
HttpService._apiLinkGenerate(HttpServiceConfig.ip, HttpServiceConfig.usessl, HttpServiceConfig.port);
HttpServiceConfig._UrlGenerate(HttpServiceConfig.ip, HttpServiceConfig.port, HttpServiceConfig.usessl);


var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
