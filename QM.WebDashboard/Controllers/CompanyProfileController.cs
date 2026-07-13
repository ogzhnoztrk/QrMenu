using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QM.Core.Services;
using QM.Models;
using QM.WebDashboard.Models;

namespace QM.WebDashboard.Controllers
{
    public class CompanyProfileController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        public IActionResult Upsert()
        {
            try
            {
                var companyProfile = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "companyProfile/profile");
                if (companyProfile.code != 200)
                {
                    return RedirectToAction("Pages", "Error", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }
                if (companyProfile.data != null)
                {
                    var profile = JsonConvert.DeserializeObject<CompanyProfile>(companyProfile.data.ToString());
                    var dto = new CompanyProfileUpsertDto
                    {
                        CompanyId=profile.CompanyId,
                        InstagramUrl=profile.InstagramUrl,
                        CompanyProfileId =profile.CompanyProfileId,
                        Location = profile.Location,
                        LogoPath=profile.LogoPath,
                        XUrl=profile.XUrl,
                        YoutubeUrl=profile.YoutubeUrl,
                        About = profile.About,
                        Logo=null,
                        Company = null
                    };
                    return View(dto);
                }
                else
                {
                    return View(new CompanyProfileUpsertDto());
                }
                
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }

        }
        [HttpPost]
        public IActionResult Upsert(CompanyProfileUpsertDto dto)
         {
            try
            {
                //güncelle
                if (dto.CompanyProfileId != null)
                {
                    var companyProfile = HttpService.RequestWithFile<CompanyProfileUpsertDto>(User.FindFirst("token")?.Value!, HttpType.Put, "companyProfile", dto);
                    if (companyProfile.code == 200)
                    {
                        TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Profil Başarıyla Güncellendi", SweetAlertIcon.success));
                        return RedirectToAction("Upsert", "CompanyProfile");

                    }
                    else
                    {
                        //Sweetalert fırlatır genel olarak bunu kullanabilrim
                        TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Hata", companyProfile.message, SweetAlertIcon.error));
                    }
                }
                // ekle
                if (dto.CompanyProfileId == Guid.Empty || dto.CompanyProfileId == null)
                {
                    var companyProfile = HttpService.RequestWithFile<CompanyProfileUpsertDto>(User.FindFirst("token")?.Value!, HttpType.Post, "companyProfile", dto);
                    if (companyProfile.code == 200)
                    {
                        TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Profil Başarıyla Eklendi", SweetAlertIcon.success));
                        return RedirectToAction("Upsert", "CompanyProfile");

                    }
                    else
                    {
                        //Sweetalert fırlatır genel olarak bunu kullanabilrim
                        TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Hata", companyProfile.message, SweetAlertIcon.error));
                    }

                }
                return View(dto);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }

        }


    }
}
