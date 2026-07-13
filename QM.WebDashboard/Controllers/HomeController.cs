using System.Buffers.Text;
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QM.Core.Models;
using QM.Core.Services;
using QM.Models;
using QM.WebDashboard.Core;
using QM.WebDashboard.Models;
using QRCoder;
using static QM.WebDashboard.Models.VMs;


namespace QM.WebDashboard.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public IActionResult Index()
        {
            if (User.IsInRole("admin"))
            {
                return RedirectToAction("IndexA", "Home");
            }
            if (User.IsInRole("company"))
            {
                return RedirectToAction("IndexC", "Home");

            }
            return View();
        }
        [Authorize(Roles ="admin")]
        public IActionResult IndexA()
        {
            return View();
        }
        [Authorize(Roles = "company")]
        public IActionResult IndexC()
        
        {
            try
            {
                var categoriesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "category/mycategories/");
                if (categoriesResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sýrasýnda Hata Olustu..."));
                }

                var subCatsResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Category/sub/allsubcats");
                if (subCatsResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sýrasýnda Hata Olustu..."));
                }
                var productsResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "product");
                if (productsResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sýrasýnda Hata Olustu..."));
                }
                var companyThemeResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "CompanyProfile/CompanyTheme");
                if (companyThemeResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sýrasýnda Hata Olustu..."));
                }
                //var companyProfileResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "CompanyProfile/profile");
                // if (companyProfileResult.code != 200)
                //{
                //    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sýrasýnda Hata Olustu..."));
                //}

                var categories = JsonConvert.DeserializeObject<List<Category>>(JsonConvert.SerializeObject(categoriesResult.data));
                var subCategories = JsonConvert.DeserializeObject<List<SubCategory>>(JsonConvert.SerializeObject(subCatsResult.data));
                var products = JsonConvert.DeserializeObject<List<Product>>(JsonConvert.SerializeObject(productsResult.data));
                var companyTheme = JsonConvert.DeserializeObject<CompanyTheme>(JsonConvert.SerializeObject(companyThemeResult.data));
                //var companyProfile = JsonConvert.DeserializeObject<CompanyProfile>(JsonConvert.SerializeObject(companyProfileResult.data));





                //image
                var vm = new CustomerHomeVm();
                string base64 = "";
                try
                {
                    using var qrGenerator = new QRCodeGenerator();
                    using var qrData = qrGenerator.CreateQrCode(companyTheme.SubDomainName + ".qr-cepte.com", QRCodeGenerator.ECCLevel.Q);
                    var qrCode = new PngByteQRCode(qrData);
                    byte[] qrBytes = qrCode.GetGraphic(20);
                    base64 = Convert.ToBase64String(qrBytes);
              

                    vm.ImageBase64 = base64;

                   
                }
                catch (Exception)
                {

                    
                }

                //veriler
                var subCatCount = subCategories.Count();
                var catCount = categories.Count();
                var prodCount = products.Count();
                vm = new CustomerHomeVm
                {
                    SubCategoryCount = subCatCount,
                    CategoryCount = catCount,
                    ProductCount = prodCount,
                    ImageBase64 = base64,
                };


                return View(vm);

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
