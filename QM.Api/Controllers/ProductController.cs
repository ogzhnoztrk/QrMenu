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
    [Authorize(Roles = "admin, company")]
    public class ProductController : ControllerBase
    {
        private readonly ProductManager _productManager;

        public ProductController(ProductManager productManager)
        {
            _productManager = productManager;
        }

        [HttpPost]
        public IActionResult AddProduct(ProductDto entity)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                _productManager.AddProduct(entity, companyId);
                return ResultHelper.Result(200, "Veri Eklendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result(ex.Message + " "+ex.InnerException.Message);
            }
        }
       
        [HttpPut]
        public IActionResult UpdateProduct(ProductDto entity)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                _productManager.UpdateProduct(entity, companyId);
                return ResultHelper.Result(200, "Veri Guncellendi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpDelete("{productId}")]
        public IActionResult DeleteProduct(Guid productId)
        {
            try
            {

                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());

                _productManager.DeleteProduct(productId, companyId);
                return ResultHelper.Result(200, "Veri Silindi");

            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

        [HttpGet("{productId}")]
        public IActionResult GetProduct(Guid productId)
        {
            try
            {
                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                var data = _productManager.GetProduct(productId, companyId);
                return ResultHelper.Result(200, "Veri Getirildi", data);



            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }
        
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            try
            {

                var companyId = Guid.Parse(User.FindFirst("company_id")!.Value.ToString());
                var data = _productManager.GetAllProducts(companyId);
                return ResultHelper.Result(200, "Veri Getirildi", data);

            }
            catch (Exception ex)
            {

                return ResultHelper.Result("Hata: " + ex.Message + " " + ex.StackTrace);
            }
        }

    }
}
