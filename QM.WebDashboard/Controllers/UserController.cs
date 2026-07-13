using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QM.Core.Models;
using QM.Core.Services;
using QM.Models;
using QM.WebDashboard.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace QM.WebDashboard.Controllers
{
    [Authorize(Roles = "admin")]
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Add()
        {
            UserInsertDto userInsertDto = new UserInsertDto();
            try
            {
                var resultCompanies =  HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Company");
                if (resultCompanies == null || resultCompanies.code != 200)
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında hata olustu"));
                var companies = JsonConvert.DeserializeObject<List<Company>>(JsonConvert.SerializeObject(resultCompanies.data));
                var resultRoles = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Role");
                if (resultRoles == null || resultRoles.code != 200)
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında hata olustu"));
                var roles = JsonConvert.DeserializeObject<List<Role>>(JsonConvert.SerializeObject(resultRoles.data));

                userInsertDto.Roles = roles;
                userInsertDto.Companies = companies;

                return View(userInsertDto);


            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }

        [HttpPost]
        public IActionResult Add(UserInsertDto userInsertDto)
        {
            try
            {               
                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Post, "User",  userInsertDto);
                if (result == null || result.code != 200)
                {
                    var resultCompanies = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Company");
                    if (resultCompanies == null || resultCompanies.code != 200)
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında hata olustu"));
                    var companies = JsonConvert.DeserializeObject<List<Company>>(JsonConvert.SerializeObject(resultCompanies.data));
                    var resultRoles = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Role");
                    if (resultRoles == null || resultRoles.code != 200)
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında hata olustu"));
                    var roles = JsonConvert.DeserializeObject<List<Role>>(JsonConvert.SerializeObject(resultRoles.data));

                    userInsertDto.Roles = roles;
                    userInsertDto.Companies = companies;
                    ModelState.AddModelError("", result.message);
                    return View(userInsertDto);
                }
               
                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Kullanıcı Başarıyla Eklendi", SweetAlertIcon.success));
                return RedirectToAction("Index", "User");
            }
            catch (Exception ex)
            {

                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));
            }
        }


        public IActionResult Edit(Guid userId)
        {
            
            
            try
            {
                var resultuser = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "User/GetUserWithUserRole/" + userId);
                if (resultuser == null || resultuser.code != 200)
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında hata olustu"));

                
               var dto  = JsonConvert.DeserializeObject<UserInsertDto>(JsonConvert.SerializeObject(resultuser.data));
             


                return View(dto);


            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }

        [HttpPost]
        public IActionResult Edit(UserInsertDto userInsertDto)
        {
            try
            {
                userInsertDto.User.Password = "0";
                userInsertDto.User.PasswordConfirm = "0";
                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Put, "User/UpdateUserWithUserRole", userInsertDto);
                if (result == null || result.code != 200)
                {
                    var resultuser = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "User/GetUserWithUserRole/" + userInsertDto.User.UserId);
                    if (resultuser == null || resultuser.code != 200)
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında hata olustu"));
                    var dto = JsonConvert.DeserializeObject<UserInsertDto>(JsonConvert.SerializeObject(resultuser.data));
                    return View(dto);

                }

                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Kullanıcı Başarıyla Eklendi", SweetAlertIcon.success));
                return RedirectToAction("Index", "User");
            }
            catch (Exception ex)
            {

                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));
            }
        }



        //API
        [HttpGet]
        public IActionResult GetUsers()
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "User");
                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }


                var data = JsonConvert.DeserializeObject<List<UserDto>>(JsonConvert.SerializeObject(result.data));



                return Json(data);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        
        [HttpPost]
        public IActionResult DeleteUser(Guid userId)
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Delete, "user/" + userId);
                if (result.code != 200)
                {
                    return BadRequest();
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }

    }
}
