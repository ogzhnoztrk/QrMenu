using System.ComponentModel.Design;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QM.Business;
using QM.Core.Helpers;
using QM.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QM.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyProfileController : ControllerBase
    {
        private readonly CompanyProfileManager _companyProfileManager;

        public CompanyProfileController(CompanyProfileManager companyProfileManager)
        {
            _companyProfileManager = companyProfileManager;
        }
        [HttpPost]
        public IActionResult AddCompanyProfile([FromForm] CompanyProfileUpsertDto companyProfileUpsertDto)
        {

            try
            {
                companyProfileUpsertDto.CompanyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                _companyProfileManager.AddCompanyProfile(companyProfileUpsertDto);
                return ResultHelper.Result(200, "Veri Eklendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result(ex.Message);
            }
        }
        [HttpPut]
        public IActionResult UpdateCompanyProfile([FromForm] CompanyProfileUpsertDto companyProfileUpsertDto)
        {

            try
            {
                companyProfileUpsertDto.CompanyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                _companyProfileManager.UpdateCompanyProfile(companyProfileUpsertDto);

                return ResultHelper.Result(200, "Veri Guncellendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result(ex.Message);
            }
        }
        [HttpGet("profile")]
        public IActionResult CompanyProfileWithCompanyId()
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                var profile = _companyProfileManager.CompanyProfileWithCompanyId(companyId);

                return ResultHelper.Result(200, "Veri getirildi", profile);

            }
            catch (Exception ex)
            {

                return ResultHelper.Result(ex.Message);
            }
        }
        [HttpDelete]
        public IActionResult DeleteCompanyProfile( )
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                _companyProfileManager.DeleteCompanyProfile(companyId);
                return ResultHelper.Result(200, "Veri silindi");


            }
            catch (Exception ex)
            {

                return ResultHelper.Result(ex.Message);
            }
        }

        [HttpGet("CompanyTheme")]
        public IActionResult GetCompanyThemeByCompanyId()
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                var cTheme = _companyProfileManager.GetCompanyThemeByCompanyId(companyId);
                return ResultHelper.Result(200, "Veri Getirldi", cTheme);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }


    }
}
