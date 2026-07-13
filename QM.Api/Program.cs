using System.Net;
using System.Security.Claims;
using System.Text;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using QM.Business.DependecyResolvers.Autofac;
using QM.Core.DataAccess;
using QM.Core.Helpers;
using QM.Core.Models.Security;
using QM.Data.Context;
using QM.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//JwtBearer token ile ilgili ayarlar
JwtModel.Configure(
    SecurityHelper.Decrypt(builder.Configuration["Jwt:Issuer"]!),
    SecurityHelper.Decrypt(builder.Configuration["Jwt:Audience"]!), 
    SecurityHelper.Decrypt(builder.Configuration["Jwt:Key"]!)
    );

SqlConConf.SqlConnectionString = builder.Configuration["ConnectionStrings:SqlConnection"];

//JwtBearer token ile ilgili ayarlar
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{

    o.Events = new JwtBearerEvents
    {
        // Token doðrulama iþlemi sýrasýnda çaðrýlýr önce 
        // baþta bearer var mý diye kontrol eder
        // Authorization header'ý alýr ve token'ý çözümleyip context'e ekler
        OnMessageReceived = context =>
        {
            // Authorization header'ý al
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

            string encryptedToken = null;

            if (!string.IsNullOrEmpty(authHeader))
            {
                // "Bearer " ile baþlýyorsa, sonrasýný al
                if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    encryptedToken = authHeader.Substring("Bearer ".Length).Trim();
                }
                else
                {
                    // Doðrudan token gönderildiyse
                    encryptedToken = authHeader.Trim();
                }
            }

            if (!string.IsNullOrEmpty(encryptedToken))
            {
                encryptedToken = WebUtility.HtmlEncode(encryptedToken);
                // Þifre çözme iþlemi
                var decryptedToken = SecurityHelper.Decrypt(encryptedToken);
                context.Token = decryptedToken;
                
            }

            return Task.CompletedTask;
        },

    };

    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = SecurityHelper.Decrypt(builder.Configuration["Jwt:Issuer"]!),
        ValidAudience = SecurityHelper.Decrypt(builder.Configuration["Jwt:Audience"]!),
        IssuerSigningKey = new SymmetricSecurityKey
        (Encoding.UTF8.GetBytes(SecurityHelper.Decrypt(builder.Configuration["Jwt:Key"]!))),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        RoleClaimType = ClaimTypes.Role,

    };
});

builder.Services.AddAuthorization();




var context = builder.Configuration.GetConnectionString("SqlConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(context));

#region AutoFac
////autofac tanim
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory()).ConfigureContainer<ContainerBuilder>(builder =>
{
    builder.RegisterModule(new AutofacBusinessModule());
});
#endregion

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "QM.Api v1");
    });
}
//else
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "QM.Api v1");
//    });
//}
    app.UseHttpsRedirection();
app.UseRouting();

app.UseStaticFiles();
app.UseAuthentication(); // ÖNCE
app.UseAuthorization();  // SONRA

app.MapControllers();

app.Run();
