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
    [Authorize(Roles = "admin, company")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryManager _categoryManager;
        public CategoryController(CategoryManager categoryManager)
        {
            _categoryManager = categoryManager;
        }
        
        [HttpPost]
        [Consumes("multipart/form-data")]
        public IActionResult AddCategory([FromForm] CategoryDto entity)
        {
            try { 
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                _categoryManager.AddCategory(entity, companyId);
                return ResultHelper.Result(200, "Veri Eklendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpPut]
        [Consumes("multipart/form-data")]
        public IActionResult UpdateCategory([FromForm] CategoryDto entity)
        {
            try
            {

                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                _categoryManager.UpdateCategory(entity, companyId);
                return ResultHelper.Result(200, "Veri Guncellendi");
                 
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
       
        [HttpGet("{id}")]
        public IActionResult GetCategory(Guid id)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                return ResultHelper.Result(200, "Veri Getirildi", _categoryManager.GetCategory(id, companyId));
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

        [HttpGet("MyCategories")]
        public IActionResult Mycategories()
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                return ResultHelper.Result(200, "Veri Getirildi", _categoryManager.MyCategories(companyId));
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(Guid id)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                _categoryManager.DeleteCategory(id, companyId);
                return ResultHelper.Result(200, "Veri Silindi");

            }
            catch (Exception ex)
            {
                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }



        #region SubCategory

        [HttpPost("sub")]
        [Consumes("multipart/form-data")]
        public IActionResult AddSubCategory([FromForm] SubCategoryDto entity)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                _categoryManager.AddSubCategory(entity, companyId);
                return ResultHelper.Result(200, "Veri Eklendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

        [HttpPut("sub")]
        [Consumes("multipart/form-data")]
        public IActionResult UpdateSubCategory([FromForm] SubCategoryDto entity)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                _categoryManager.UpdateSubCategory(entity, companyId);
                return ResultHelper.Result(200, "Veri Guncellendi");

            }
            catch (Exception ex) 
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpGet("sub/allsubcats")]
        public IActionResult GetAllSubCat()
        {

            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                var data = _categoryManager.GetAllSubCategories(companyId);

                return ResultHelper.Result(200, "Veri Getirildi", data);
            }
            catch (Exception ex)
            {
                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }

        }
       
        [HttpGet("sub/{id}")]
        public IActionResult GetSubCategory(Guid id)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                var data = _categoryManager.GetSubCategory(id, companyId);

                return ResultHelper.Result(200, "Veri Getirildi", data);
            }
            catch (Exception ex)
            {
                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpGet("sub/MySubCategories/{categoryId}")]
        public IActionResult MySubCategories(Guid categoryId)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                var data = _categoryManager.MySubCategories(companyId, categoryId);

                return ResultHelper.Result(200, "Veri Getirildi", data);
            }
            catch (Exception ex)
            {
                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

        [HttpDelete("sub/{subCatid}")]
        public IActionResult DeleteSubCategory(Guid subCatid)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                _categoryManager.DeleteSubCategory(subCatid, companyId);

                return ResultHelper.Result(200, "Veri Silindi");
            }
            catch (Exception ex)
            {
                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

        #endregion

    }
}
