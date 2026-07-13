using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using QM.Core.Helpers;
using QM.Core.Services;
using QM.Models.VMs;

namespace QM.WebDashboard.Controllers
{
    public class AccountController : Controller
    {
        public async Task<IActionResult> Login(LoginVm loginVm)
        {
            ///1-jwt var mı kontrol et
            ///2-JWT'nin suresi geçmiş mi onu kontrol et geçmiş ise tekrar eski jwt'yi sil ve girişe yonlendir
            ///3-jwt var ise jwt yi parçala ve claims ıdentity'e ekle
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            if (Request.Cookies["jwt"] == null)
            {

                return View();
            }
          
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var tokenDecrypted = SecurityHelper.Decrypt(Request.Cookies["jwt"]!);
                var jwtToken = handler.ReadToken(tokenDecrypted) as JwtSecurityToken;



                var expValue = jwtToken.Claims.FirstOrDefault(x => x.Type == "exp")?.Value;
                if (string.IsNullOrEmpty(expValue))
                {
                    Response.Cookies.Delete("jwt");
                    return View();
                }

                var expUnix = long.Parse(expValue);
                var tokenDate = DateTimeOffset.FromUnixTimeSeconds(expUnix).UtcDateTime;

                if (tokenDate < DateTime.UtcNow)
                {
                    Response.Cookies.Delete("jwt");
                    return View();
                }

                // 👉 TOKEN GEÇERLİ – CLAIMS EKLEME
                var claims = new List<Claim>();

                var role = jwtToken.Claims.FirstOrDefault(x => x.Type == "role")?.Value;
                var userId = jwtToken.Claims.FirstOrDefault(x => x.Type == "user_id")?.Value;
                var companyId = jwtToken.Claims.FirstOrDefault(x => x.Type == "company_id")?.Value;

                if (!string.IsNullOrEmpty(role))
                    claims.Add(new Claim(ClaimTypes.Role, role));

                if (!string.IsNullOrEmpty(userId))
                    claims.Add(new Claim("user_id", userId));

                if (!string.IsNullOrEmpty(companyId))
                    claims.Add(new Claim("company_id", companyId));
                
                if (!string.IsNullOrEmpty(Request.Cookies["jwt"]))
                    claims.Add(new Claim("token", Request.Cookies["jwt"]!));


                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme
                    
                );

                HttpContext.User = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity),
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTime.UtcNow.AddHours(6),
                    }
                );
                Response.Cookies.Delete("jwt");

                return RedirectToAction("Index", "Home");
            }
            catch
            {
                Response.Cookies.Delete("jwt");
                return View();
            }

        }

        [HttpPost]
        public IActionResult LoginPost(LoginVm loginVm)
        {

            try
            {
                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Bilgileri Eksiksiz giriniz");
                    return View("Login", loginVm);
                }
                   

                var result = HttpService.Request(null, HttpType.Post, "Auth", loginVm);
               
                    if (result.code.ToString() == "200")
                    {
                        // "data" alanını al
                        string data = result.data.ToString();
                        Response.Cookies.Append(
                            "jwt",
                            data,
                            new CookieOptions
                            {
                                HttpOnly = true, // Cookie'ye JavaScript erişimini engeller
                                Secure = false,
                                SameSite = SameSiteMode.Strict, // CSRF saldırılarını önlemek için güçlendirilmiş güvenlik
                                Expires = DateTime.UtcNow.AddHours(6), // Cookie'nin son kullanma tarihi
                                Path = "/"
                            });
                        return RedirectToAction("Login", loginVm);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı");
                        return View("Login", loginVm);
                    }
                
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("Login", loginVm);
            }
        }

        public async Task<IActionResult> LogoutAsync()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "home");
        }
    }
}
