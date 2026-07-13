using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Roles = "admin")]
    public class CompanyController : ControllerBase
    {
        private readonly CompanyManager _companyManager;

        public CompanyController(CompanyManager companyManager)
        {
            _companyManager = companyManager;
        }

        [HttpGet]
        [Authorize(Roles ="admin")]
        public IActionResult GetAll()
        {
            try
            {
                var data = _companyManager.GetAllCompanies();
                return ResultHelper.Result(200, "Veriler Getirildi", data);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " +  ex.StackTrace);
            }
        }
        
        [HttpPost]
        [Authorize(Roles = "admin")]
        public IActionResult Add(Company entity)
        {
            try
            {
                _companyManager.AddCompany(entity);
                return ResultHelper.Result(200, "Veri Eklendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpGet("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult GetById(Guid id)
        {
            try
            {
                var data = _companyManager.GetCompany(id);
                return ResultHelper.Result(200, "Veri Getirildi", data);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpPut]
        [Authorize(Roles = "admin")]
        public IActionResult Update(Company entity)
        {
            try
            {
                _companyManager.UpdateCompany(entity);
                return ResultHelper.Result(200, "Veri Güncellendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public IActionResult Delete(Guid id) 
        {
            try
            {
                _companyManager.DeleteCompany(id);
                return ResultHelper.Result(200, "Veri Silindi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }



        #region CompanyThemes   
        [HttpPost("CompanyTheme")]
        public IActionResult AddCompanyTheme(CompanyThemeAddDto companyTheme)
        {
            try
            {

                _companyManager.AddCompanyTheme(companyTheme);
                return ResultHelper.Result(200, "Veri Eklendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message );
            }
        }
        
        [HttpPut("CompanyTheme")]
        public IActionResult UpdateCompanyTheme(CompanyThemeAddDto companyTheme)
        {
            try
            {
                _companyManager.UpdateCompanyTheme(companyTheme);
                return ResultHelper.Result(200, "Veri Guncellendi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message);
            }
        }
        
        [HttpDelete("CompanyTheme/{companyThemeId}")]
        public IActionResult DeleteCompanyTheme(Guid companyThemeId)
        {
            try
            {
                _companyManager.DeleteCompanyTheme(companyThemeId);
                return ResultHelper.Result(200, "Veri Silindi");
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

      
        
        [HttpGet("CompanyTheme/{companyThemeId}")]
        public IActionResult GetCompanyTheme(Guid companyThemeId)
        {
            try
            {
                var cTheme = _companyManager.GetCompanyTheme(companyThemeId);
                return ResultHelper.Result(200, "Veri Getirldi",cTheme);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpGet("CompanyTheme/all")]
        public IActionResult GetCompanyThemes()
        {
            try
            {
                var cTheme = _companyManager.GetCompanyThemes( );
                return ResultHelper.Result(200, "Veriler Getirldi", cTheme); ;
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        
        #endregion


    }
}
