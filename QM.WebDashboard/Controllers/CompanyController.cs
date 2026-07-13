using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QM.Core.Helpers;
using QM.Core.Models;
using QM.Core.Services;
using QM.Models;
using QM.WebDashboard.Models;

namespace QM.WebDashboard.Controllers
{
    [Authorize(Roles ="admin")]
    public class CompanyController : Controller
    {
        #region Company
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Edit(string companyId)
        {
            try
            {
                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "company/" + companyId);

                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }

                var data = JsonConvert.DeserializeObject<Company>(JsonConvert.SerializeObject(result.data));
                return View(data);

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult Edit(Company company)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Bilgileri Eksiksiz giriniz");
                    return View();
                }


                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Put, "Company", company);

                if (result.code != 200)
                {
                    ModelState.AddModelError("", "Istek Sırasında Hata Olustu Guncellenemedi...");

                    return View();
                }

                var data = JsonConvert.DeserializeObject<Company>(JsonConvert.SerializeObject(result.data));


                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Firma Başarıyla Güncellendi", SweetAlertIcon.success));

                return RedirectToAction("Index", "Company");

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        public IActionResult Add()
        {
            try
            {

                return View();

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult Add(Company company)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    ModelState.AddModelError("", "Bilgileri Eksiksiz giriniz");
                    return View();
                }


                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Post, "Company", company);

                if (result.code != 200)
                {
                    ModelState.AddModelError("", "Istek Sırasında Hata Olustu Guncellenemedi...");

                    return View();
                }

                var data = JsonConvert.DeserializeObject<Company>(JsonConvert.SerializeObject(result.data));


                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Firma Başarıyla Eklendi", SweetAlertIcon.success));

                return RedirectToAction("Index", "Company");

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        //API
        [HttpGet]
        public IActionResult GetCompanies()
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "company");
                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }


                var data = JsonConvert.DeserializeObject<List<Company>>(JsonConvert.SerializeObject(result.data));



                return Json(data);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult CompanyDelete(Guid companyId)
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Delete, "Company/" + companyId);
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
        #endregion


        #region CompanyTheme
        public IActionResult CompanyThemes()
        {
            return View();
        }
        public IActionResult AddCompanyTheme()
        {


            try
            {
                CompanyThemeAddDto themeAddDto = new CompanyThemeAddDto();
                var companiesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "company");
                if (companiesResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }
                
                var themesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "theme/all");
                if (themesResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }
                themeAddDto.Companies = JsonConvert.DeserializeObject<List<Company>>(companiesResult.data.ToString());
                themeAddDto.Themes = JsonConvert.DeserializeObject<List<Theme>>(themesResult.data.ToString());
                return View(themeAddDto);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }


        }
        [HttpPost]
        public IActionResult AddCompanyTheme(CompanyThemeAddDto themeAddDto)
        {
            try
            {
                themeAddDto.Themes = new List<Theme>();
                themeAddDto.Companies = new List<Company>();
                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Post, "Company/CompanyTheme", themeAddDto);
                if (result.code != 200) 
                {
                    ModelState.AddModelError("", result.message);

                    themeAddDto = new CompanyThemeAddDto();
                    var companiesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "company");
                    if (companiesResult.code != 200)
                    {
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                    }

                    var themesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "theme/all");
                    if (themesResult.code != 200)
                    {
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                    }
                    themeAddDto.Companies = JsonConvert.DeserializeObject<List<Company>>(companiesResult.data.ToString());
                    themeAddDto.Themes = JsonConvert.DeserializeObject<List<Theme>>(themesResult.data.ToString());
                    return View(themeAddDto);
                }
                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Tema Başarıyla olusturuldu", SweetAlertIcon.success));
                return RedirectToAction("CompanyThemes", "Company");

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        
        public IActionResult EditCompanyTheme(Guid companyThemeId)
        {
            try
            {
                CompanyThemeAddDto themeAddDto = new CompanyThemeAddDto();
                var companiesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "company");
                if (companiesResult.code != 200)
                {
                    return RedirectToAction("Pages", "Error", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }

                var themesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "theme/all");
                if (themesResult.code != 200)
                {
                    return RedirectToAction("Pages", "Error", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }

                var companyThemeResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "company/CompanyTheme/"+companyThemeId);
                if (companyThemeResult.code != 200)
                {
                    return RedirectToAction( "Pages", "Error", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }
                var companyTheme = JsonConvert.DeserializeObject<CompanyTheme>(companyThemeResult.data.ToString());

                themeAddDto.CompanyThemeId = companyThemeId;
                themeAddDto.Companies = JsonConvert.DeserializeObject<List<Company>>(companiesResult.data.ToString());
                themeAddDto.Themes = JsonConvert.DeserializeObject<List<Theme>>(themesResult.data.ToString());
                themeAddDto.SubDomainName = companyTheme.SubDomainName;
                themeAddDto.ThemeId = companyTheme.ThemeId;
                themeAddDto.CompanyId = companyTheme.CompanyId;


                return View(themeAddDto);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult EditCompanyTheme(CompanyThemeAddDto themeAddDto)
        {
            try
            {
                themeAddDto.Themes = new List<Theme>();
                themeAddDto.Companies = new List<Company>();
                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Put, "Company/CompanyTheme", themeAddDto);
                if (result.code != 200)
                {
                    ModelState.AddModelError("", result.message);

                    themeAddDto = new CompanyThemeAddDto();
                    var companiesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "company");
                    if (companiesResult.code != 200)
                    {
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                    }

                    var themesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "theme/all");
                    if (themesResult.code != 200)
                    {
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                    }
                    themeAddDto.Companies = JsonConvert.DeserializeObject<List<Company>>(companiesResult.data.ToString());
                    themeAddDto.Themes = JsonConvert.DeserializeObject<List<Theme>>(themesResult.data.ToString());
                    return View(themeAddDto);
                }
                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Tema Başarıyla Guncellendi", SweetAlertIcon.success));
                return RedirectToAction("CompanyThemes", "Company");

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        //API
        [HttpGet]
        public IActionResult GetCompanyThemes()
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "company/CompanyTheme/all");
                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }


                var data = JsonConvert.DeserializeObject<List<CompanyTheme>>(JsonConvert.SerializeObject(result.data));



                return Json(data);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }

        [HttpPost]
        public IActionResult CompanyThemeDelete(Guid companyThemeId)
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Delete, "Company/CompanyTheme/" + companyThemeId);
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

        #endregion

        #region Theme
        public IActionResult Themes()
        {
            return View();
        }

        public IActionResult AddTheme()
        {


            try
            {
               
                return View();
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }


        }
        [HttpPost]
        public IActionResult AddTheme(Theme theme)
        {
            try
            {
               
                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Post, "theme", theme);
                if (result.code != 200)
                {
                   
                    return View(theme);
                }
                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Tema Başarıyla Eklendi", SweetAlertIcon.success));
                return RedirectToAction("Themes", "Company");

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        public IActionResult EditTheme(Guid themeId)
        {
            try
            {
                var themeResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "theme/" + themeId);
                if (themeResult.code != 200)
                {
                    return RedirectToAction("Pages", "Error", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }

                var theme = JsonConvert.DeserializeObject<Theme>(themeResult.data.ToString());

                return View(theme);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult EditTheme(Theme theme)
        {
            try
            {

                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Put, "theme", theme);
                if (result.code != 200)
                {
                    ModelState.AddModelError("", result.message);


                    return View(theme);
                }
                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Tema Başarıyla Guncellendi", SweetAlertIcon.success));
                return RedirectToAction("Themes", "Company");

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }

        //API
        [HttpGet]
        public IActionResult GetThemes()
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "theme/all");
                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }


                var data = JsonConvert.DeserializeObject<List<Theme>>(JsonConvert.SerializeObject(result.data));



                return Json(data);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult ThemeDelete(Guid themeId)
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Delete, "theme/" + themeId);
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

       
        #endregion


    }
}
