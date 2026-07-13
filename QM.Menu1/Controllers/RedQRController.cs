using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QM.Core.Services;
using QM.Menu1.Models;
using QM.Menu1.Models.VMs;
using QM.Models;

namespace QM.Menu1.Controllers
{
    public class RedQRController : Controller
    {
        private readonly ILogger<RedQRController> _logger;

        public RedQRController(ILogger<RedQRController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                var responseCompany = HttpService.Request(null, HttpType.Get, "WebContent/Categories?companyId=" + HttpContext.Request.Cookies["companyId"]);
                if (responseCompany.code !=200)
                    return RedirectToAction("Error", "RedQr");

                HomeVm homeVm = new HomeVm();
                homeVm.Categories = JsonConvert.DeserializeObject<List<Category>>(JsonConvert.SerializeObject(responseCompany!.data!))!;
                
                return View(homeVm);
            }
            catch (Exception ex)
            {

                return RedirectToAction("Error", "RedQr");

            }
        }
        public IActionResult SubCategories(Guid categoryId)
        {
            try
            {



                var responseSubCat = HttpService.Request(null, HttpType.Get, "WebContent/SubCategories?categoryId=" + categoryId);
                if (responseSubCat.code != 200)
                    return RedirectToAction("Error", "RedQr");

                SubCategoryVm subCategoryVm = new SubCategoryVm();
                subCategoryVm.SubCategories = JsonConvert.DeserializeObject<List<SubCategory>>(JsonConvert.SerializeObject(responseSubCat!.data!))!;
                

                //eðer ürün varsa ürünler de getirilecek
                var productsResult = HttpService.Request(null, HttpType.Get, "WebContent/ProductsWithCat/" + categoryId);

                var products = JsonConvert.DeserializeObject<List<Product>>(JsonConvert.SerializeObject(productsResult!.data!))!;
                if (products.Count>0)
                {
                    subCategoryVm.Products = products;
                }

                if (subCategoryVm.SubCategories.Count < 1 && products.Count < 1)
                    return RedirectToAction("Error", "RedQr", new { _message = "Liste Boþ" });
                 

                  
                return View(subCategoryVm);
            }
            catch (Exception ex)
            {

                return RedirectToAction("Error", "RedQr");

            }
        }
        public IActionResult Products(Guid subCategoryId)
        {
            try
            {
                var responseProducts = HttpService.Request(null, HttpType.Get, "WebContent/Products?subcategoryId=" + subCategoryId);
                if (responseProducts.code != 200)
                    return RedirectToAction("Error", "RedQr");

                ProductsVm productsVm = new ProductsVm();
                productsVm.Products = JsonConvert.DeserializeObject<List<Product>>(JsonConvert.SerializeObject(responseProducts!.data!))!;
                if (productsVm.Products.Count < 1)
                    return RedirectToAction("Error", "RedQr", new { _message = "Liste Boþ" });
                return View(productsVm);
            }
            catch (Exception ex)
            {

                return RedirectToAction("Error", "RedQr");

            }
        }
        public IActionResult Privacy()
        {
            return View();
        }

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(string? _message)
        {

            return View("Error", _message);
        }
    }
}
