using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QM.Business;
using QM.Core.Helpers;
using QM.Models;

namespace QM.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin")]
    public class RoleController : ControllerBase
    {
        private readonly RoleManager _roleManager;

        public RoleController(RoleManager roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpPost]
        public IActionResult  AddRole(Role role)
        {
            try
            {
                _roleManager.AddRole(role);
                return ResultHelper.Result(200, "Veri Eklendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        [HttpPut]
        public IActionResult  UpdateRole(Role role)
        {
            try
            {
                _roleManager.UpdateRole(role);
                return ResultHelper.Result(200, "Veri Guncellendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        [HttpGet]
        public IActionResult GetAllRoles()
        {
            try
            {

                return ResultHelper.Result(200, "Veriler Getirildi", _roleManager.GetAllRoles());
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

        [HttpPost("{{userid}}/{{roleid}}")]
        public IActionResult AddRoleToUser(Guid userId, Guid roleId)
        {
            try
            {

                _roleManager.AddRoleToUser(userId, roleId);
                return ResultHelper.Result(200, "Veri Eklendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
       
        [HttpPut("{{userid}}/{{roleid}}")]
        public IActionResult UpdateRoleDetailFromUser(Guid userId, Guid roleId)
        {
            try
            {

                _roleManager.UpdateRoleDetailFromUser(userId, roleId);
                return ResultHelper.Result(200, "Veri Guncellendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

    }
}
