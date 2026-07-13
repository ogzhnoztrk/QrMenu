using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QM.Core.Helpers;
using QM.Core.Models;
using QM.Core.Services;
using QM.Models;
using QM.WebDashboard.Models;

namespace QM.WebDashboard.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Add()
        {
            try
            {
                ProductDto productDto = new ProductDto();
                var subCategoriesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "category/sub/allsubcats");
                if (subCategoriesResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }
                var subcategories = JsonConvert.DeserializeObject<List<SubCategory>>(JsonConvert.SerializeObject(subCategoriesResult.data));

                var categoriesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Category/MyCategories");
                if (categoriesResult.code !=200 )
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }
                var categories = JsonConvert.DeserializeObject<List<Category>>(JsonConvert.SerializeObject(categoriesResult.data));



                productDto.Categories = categories;
                productDto.SubCategories = subcategories;
                return View(productDto);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult Add(ProductDto dto)
        { 


            try
            {
                dto.Categories = new List<Category>();
                dto.SubCategories = new List<SubCategory>();
                var result = HttpService.RequestWithFile<ProductDto>(User.FindFirst("token")?.Value!, HttpType.Post, "Product", dto);
                if (result.code != 200)
                {
                    ModelState.AddModelError("", result.message);
                    ProductDto productDto = new ProductDto();
                    var subCategoriesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "category/sub/allsubcats");
                    if (subCategoriesResult.code != 200)
                    {
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                    }
                    var subcategories = JsonConvert.DeserializeObject<List<SubCategory>>(JsonConvert.SerializeObject(subCategoriesResult.data));
                    productDto.SubCategories = subcategories;
                    return View(productDto);
                }
                

                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Ürün Başarıyla Eklendi", SweetAlertIcon.success));
                return RedirectToAction("Index", "Product");



            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));
            }
        }

        public IActionResult Edit(Guid productId)
        {
            try
            {
                ProductDto productDto = new ProductDto();
                var subCategoriesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "category/sub/allsubcats");
                if (subCategoriesResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                } 
                var productResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "product/"+productId);
                if (productResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }

                var categoriesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Category/MyCategories");
                if (categoriesResult.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }

               
                var subcategories = JsonConvert.DeserializeObject<List<SubCategory>>(JsonConvert.SerializeObject(subCategoriesResult.data));
                var categories = JsonConvert.DeserializeObject<List<Category>>(JsonConvert.SerializeObject(categoriesResult.data));
                var productDtoResult = JsonConvert.DeserializeObject<ProductDto>(JsonConvert.SerializeObject(productResult.data));
                
                productDto = productDtoResult;
                productDto.Categories = categories;
                productDto.SubCategories = subcategories;


                if (productDto.CategoryId == null)
                {
                    var subCat = subcategories.Find(x => x.SubCategoryId == productDto.SubCategoryId);
                    productDto.CategoryId = subCat.CategoryId;
                }

                return View(productDto);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult Edit(ProductDto dto) 
        {
            // post istek yollanacak
            //başarısız ise aynıo sayfaya yonlendirecek tekrardan ProductDto olusturulup 
            // başarılı ise urun id'si ile birlikte bir dosya açılacak fotograf onun adında yuklencek
            // yuklendikten sonra indexe donecek
            //FileOpsHelper fileOpsHelper = new FileOpsHelper();


            try
            {
                //if (dto.photo != null)
                //{
                //    var fileOps = fileOpsHelper.UploadFileAsync(dto.photo, "Product", product.ProductId.ToString());
                //    product.PhotoPath = fileOps.Result;
                //    fileOps.Wait();
                //}
                dto.SubCategories = new List<SubCategory>();
                dto.Categories = new List<Category>();
                var result = HttpService.RequestWithFile<ProductDto>(User.FindFirst("token")?.Value!, HttpType.Put, "Product", dto);
                if (result.code != 200)
                {
                    ModelState.AddModelError("", result.message);
                    ProductDto productDto = new ProductDto();
                    var subCategoriesResult = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "category/sub/allsubcats");
                    if (subCategoriesResult.code != 200)
                    {
                        return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                    }
                    var subcategories = JsonConvert.DeserializeObject<List<SubCategory>>(JsonConvert.SerializeObject(subCategoriesResult.data));
                    productDto.SubCategories = subcategories;
                    return View(productDto);
                }


                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Ürün Güncelleme Başarılı", SweetAlertIcon.success));
                return RedirectToAction("Index", "Product");



            }
            catch (Exception ex)
            {

                //if (dto.photo != null)
                //{
                //    fileOpsHelper.DeleteFile(dto.photo, "Product", product.ProductId.ToString());


                //}
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));
            }

        }

        //API
        [HttpGet]
        public IActionResult GetProducts()
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "product");
                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }


                var data = JsonConvert.DeserializeObject<List<Product>>(JsonConvert.SerializeObject(result.data));



                return Json(data);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpPost]
        public IActionResult Delete(Guid productId)
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Delete, "product/"+productId);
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
