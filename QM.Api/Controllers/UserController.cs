using System.Security.Claims;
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
    //[Authorize(Roles = "admin")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager _UserManager;

        public UserController(UserManager UserManager)
        {
            _UserManager = UserManager;
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public IActionResult GetAll()
        {
            try
            {
                var data = _UserManager.GetAllUsersDto();
                return ResultHelper.Result(200, "Veriler Getirildi", data);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpPost]
        [Authorize(Roles = "admin")]
        public IActionResult Add(UserInsertDto entity)
        {
            try
            {
                _UserManager.AddUserWithRole(entity);
                return ResultHelper.Result(200, "Veri Eklendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message );
            }
        }
        
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            try
            {
                Guid userId;

                if (User.IsInRole("admin"))
                {
                    userId = id;
                }
                else
                {
                    var userIdClaim = User.FindFirst("user_id");
                    if (userIdClaim == null)
                        return Unauthorized("Token geçersiz");

                    userId = Guid.Parse(userIdClaim.Value);
                }

                var user = _UserManager.GetUser(userId);

                return ResultHelper.Result(200, "Veri Getirildi", user);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        [HttpGet("GetUserWithUserRole/{userId}")]
        public IActionResult GetUserWithUserRole(Guid userId)
        {
            try
            {
               
                var user = _UserManager.GetUserWithUserRole(userId);

                return ResultHelper.Result(200, "Veriler Getirildi", user);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message);
            }
        }
        [HttpPut("UpdateUserWithUserRole")]
        public IActionResult UpdateUserWithUserRole(UserInsertDto entity)
        {
            try
            {
               
                _UserManager.UpdateUserWithRole(entity);
                return ResultHelper.Result(200, "veri güncellendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message);
            }
        }
        [HttpDelete("{userId}")]
        public IActionResult DeletUser(Guid userId)
        {
            try
            {

                _UserManager.DeleteUser(userId);
                return ResultHelper.Result(200, "veri silindi");
            }
            catch (Exception ex) 
            {

                return ResultHelper.Result("Hata: " + ex.Message);
            }
        }

        [HttpPut]
        public IActionResult Update(User entity)
        {
            try
            {
                if (!User.IsInRole("admin"))
                {
                    // ❗ Admin değilse JWT'den zorla al
                    entity.UserId = Guid.Parse(User.FindFirst("user_id")!.Value);
                    entity.CompanyId = Guid.Parse(User.FindFirst("company_id")!.Value);
                }

                _UserManager.UpdateUser(entity);

                return ResultHelper.Result(200, "Veri Güncellendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
    }
}
