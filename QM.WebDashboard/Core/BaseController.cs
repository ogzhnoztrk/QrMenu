using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json.Linq;
using QM.Core.Helpers;
using QM.Core.Services;

namespace QM.WebDashboard.Core
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            // JWT'yi dondormek icin
            if (Request.Cookies["jwt"] != null)
            {
                var handler = new JwtSecurityTokenHandler();

                //şifreli gelen jwt den bilgilerin okunması
                var tokenDecrypted = SecurityHelper.Decrypt(Request.Cookies["jwt"]);


                var jsonToken = handler.ReadToken(tokenDecrypted) as JwtSecurityToken;

                //token süresinin alınması      
                var ticks = long.Parse(jsonToken.Claims.First(q => q.Type.Equals("exp")).Value);
                var tokenDate = DateTimeOffset.FromUnixTimeSeconds(ticks).UtcDateTime;
                var now = DateTime.Now.ToUniversalTime();

                // tokenin süresi dolmuş ise login sayfasına yönlendir ve eski jwt yi sil
                if (!(tokenDate >= now))
                {
                    Response.Cookies.Delete("jwt");
                    context.Result = RedirectToAction("Login", "Account");
                }
                else // token hala geçerli ise kullanıcı bilgilerini viewbag'e ekle url kısmında girilen konuma yönlendir
                {
                    // Claims JSON olarak okuma
                    var claimsJson = new JObject();
                    foreach (var claim in jsonToken.Claims)
                    {
                        claimsJson.Add(claim.Type, claim.Value);
                    }

                    var claims = jsonToken.Claims.ToList();
                    // 2. Kimlik oluşturuyoruz
                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    
                    
                    
                    
                    
                    
                    // 3. Tarayıcıya çerez olarak yazıyoruz
                    //HttpContext.SignInAsync(
                    //    CookieAuthenticationDefaults.AuthenticationScheme,
                    //    new ClaimsPrincipal(claimsIdentity)
                    //).Wait();
                    //ViewBag.Roles = claimsJson["role"] ?? "null";
                    //ViewBag.KullaniciAdiSoyadi = (claimsJson["kullanici_adi"].ToString()) + " " + claimsJson["kullanici_soyadi"].ToString(); // kullanıcının adı ve soyadı
                    //ViewBag.KullaniciAdi = claimsJson["kullanici_adi"]; // kullanıcının adı
                    //ViewBag.KullaniciSoyadi = claimsJson["kullanici_soyadi"]; // kullanıcının adı ve soyadı
                    //ViewBag.KullaniciGuid = (claimsJson["kullanici_id"] + "").ToUpper(); // kullanıcının guid'i
                    //ViewBag.Role = (claimsJson["role"]); // kullanıcının rolü
                    //ViewBag.Jwt = Request.Cookies["jwt"]; // şifresi çözülmüş token
                    //ViewBag.ApiLink = HttpService.ApiLink;







                }
            }
            else
            {
                //jwt oluşturmadan herhangi bir ayfaya erişilmeye çalısıldığında login sayfasına redirect et
                if (!(context.RouteData.Values["action"].ToString() == "login" || context.RouteData.Values["action"].ToString() == "Login"))
                {
                    context.Result = RedirectToAction("Login", "Account");
                }
            }



        }



    }
}
