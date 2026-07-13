using System.ComponentModel.Design;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QM.Core.Services;
using QM.Menu1.Models;
using QM.Models;

namespace QM.Menu1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var host = HttpContext.Request.Host.Host;
             
            //var subdomain = host.Split('.')[0];
            var subdomain = "barkodkafe";


            try

            {
                
                
                var response = HttpService.Request(null, HttpType.Get, "WebContent/me/" + subdomain);
                if (response.code != 200)
                    return RedirectToAction("Error", "Home");

                var deserilized = JsonConvert.DeserializeObject<CompanyTheme>(response.data.ToString());


                var cookieOptions = new CookieOptions
                {
                    //Domain = ".qr-cepte.com",   // tüm subdomainler için
                    Path = "/",
                    HttpOnly = true,           // JS erişemesin
                    Secure = true,             // sadece HTTPS
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTime.UtcNow.AddDays(7)
                };

                HttpContext.Response.Cookies.Append("companyId", deserilized.CompanyId.ToString(), cookieOptions);
                HttpContext.Response.Cookies.Append("themeName", deserilized.Theme.Name, cookieOptions);
                HttpContext.Response.Cookies.Append("Company", JsonConvert.SerializeObject(deserilized.Company), cookieOptions);

                var profileResponse = HttpService.Request(null, HttpType.Get, "WebContent/profile/" + deserilized.CompanyId);
                if (response.code != 200)
                    return RedirectToAction("Error", "Home");

                var profile = JsonConvert.DeserializeObject<CompanyProfile>(JsonConvert.SerializeObject(profileResponse.data));
                HttpContext.Response.Cookies.Append("profile", JsonConvert.SerializeObject(profile), cookieOptions);



                return RedirectToAction("Index", deserilized.Theme.Name);


            }
            catch (Exception ex)
            {

                return RedirectToAction("Error", "Home");
            }


            //burada subdomain ile istek atılacak ve firmaid ve tema adı gelecek gelen tema adını RedQr GeldiVarsayalım

            //return View($"~/Views/Themes/{dto.Theme.Name}/Index.cshtml");       }
        }
        public IActionResult Error()
        {
            return View();
        }
    }
}
