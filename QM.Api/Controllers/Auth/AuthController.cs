using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QM.Business.Auth;
using QM.Core.Helpers;
using QM.Core.Models;
using QM.Models;
using QM.Models.VMs;

namespace QM.Api.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthManager _authManager;

        public AuthController(AuthManager authManager)
        {
            _authManager = authManager;
        }


        [HttpPost]
        public IActionResult Token(LoginVm loginVm)
        {
            
            try
            {
                return ResultHelper.Result(200, "Token Olusturuldu", _authManager.Token(loginVm));
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
    }
}
