using System.ComponentModel.Design;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QM.Business;
using QM.Business.Web;
using QM.Core.Helpers;
using QM.Models;

namespace QM.Api.Controllers.Web
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebContentController : ControllerBase
    {
        private readonly WebContentManager _webContentManager;

        public WebContentController(WebContentManager webContentManager)
        {
            _webContentManager = webContentManager;
        }

        [HttpGet("me/{subDomain}")]
        public IActionResult Me(string subDomain)
        {
            try
            {
                var me = _webContentManager.Me(subDomain);
                return ResultHelper.Result(200, "Veriler Getirildi", me);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata:" + ex.InnerException);

            }

        }

        [HttpGet("profile/{companyId}")]
        public IActionResult CompanyProfile(Guid companyId)
        {
            try
            {
                var me = _webContentManager.CompanyProfile(companyId);
                return ResultHelper.Result(200, "Veriler Getirildi", me);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata:" + ex.InnerException);

            }

        }

        [HttpGet("Categories")]
        public IActionResult Categories(Guid companyId)
        {
            try
            {
                Thread.Sleep(500);

                var categories = _webContentManager.Categories(companyId);
                return ResultHelper.Result(200, "Veriler Getirildi", categories);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata:"+ ex.InnerException);

            }

        }
        [HttpGet("SubCategories")]
        public IActionResult SubCategories(/*Guid companyId,*/ Guid categoryId)
        {
            try
            {
                var subCategories = _webContentManager.SubCategories(/*companyId, */categoryId);

                return ResultHelper.Result(200, "Veriler Getirildi", subCategories);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata:" + ex.InnerException);

            }
        }

        [HttpGet("Products")]
        public IActionResult Products(/*Guid companyId, */Guid subcategoryId)
        {
            try
            {
                var products = _webContentManager.Products(subcategoryId);

                return ResultHelper.Result(200, "Veriler Getirildi", products);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata:" + ex.InnerException);

            }
        }

        [HttpGet("ProductsWithCat/{categoryId}")]
        public IActionResult ProductsWithCategory(Guid categoryId)
        {
            try
            {
                var products = _webContentManager.ProductsWithCategoryId(categoryId);

                return ResultHelper.Result(200, "Veriler Getirildi", products);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata:" + ex.InnerException);

            }
        }

        [HttpGet("Products/{companyId}")]
        public IActionResult GetAllFavoriteProducts(Guid companyId)
        {
            try
            {
                var products = _webContentManager.GetAllFavoriteProduccts(companyId);

                return ResultHelper.Result(200, "Veriler Getirildi", products);
            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata:" + ex.InnerException);

            }
        }
    }
}
