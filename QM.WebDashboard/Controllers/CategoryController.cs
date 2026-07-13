using System.ComponentModel.Design;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using QM.Core.Helpers;
using QM.Core.Models;
using QM.Core.Services;
using QM.Models;
using QM.WebDashboard.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace QM.WebDashboard.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        #region Categories
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add()
        {
            return View(new CategoryDto());
        }
        [HttpPost]
        public IActionResult Add(CategoryDto categoryDto)
        {
     
            categoryDto.CategoryId = Guid.NewGuid();


            try
            {

                var result = HttpService.RequestWithFile<CategoryDto>(User.FindFirst("token")?.Value!, HttpType.Post, "Category", categoryDto);

                if (result.code != 200)
                {
                    ModelState.AddModelError("", "Istek Sırasında Hata Olustu Guncellenemedi...");

                    return View(new CategoryDto());
                }

                var data = JsonConvert.DeserializeObject<Category>(JsonConvert.SerializeObject(result.data));


                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Firma Başarıyla Eklendi", SweetAlertIcon.success));

                return RedirectToAction("Index", "Category");

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }


        public IActionResult Edit(Guid categoryId)
        {
            try
            {
                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "category/" + categoryId);

                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }

                var data = JsonConvert.DeserializeObject<CategoryDto>(JsonConvert.SerializeObject(result.data));
                return View(data);

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }

        [HttpPost]
        public IActionResult Edit(CategoryDto categoryDto)
        {
            

            try
            {

  
                categoryDto.CompanyId = Guid.Parse(User.FindFirst("company_id").Value);

                var result = HttpService.RequestWithFile(User.FindFirst("token")?.Value!, HttpType.Put, "Category", categoryDto);

                if (result.code != 200)
                {
                    ModelState.AddModelError("", "Istek Sırasında Hata Olustu Guncellenemedi...");

                    return View(new CategoryDto());
                }

                var data = JsonConvert.DeserializeObject<Category>(JsonConvert.SerializeObject(result.data));


                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Kategori Başarıyla Güncellendi", SweetAlertIcon.success));

                return RedirectToAction("Index", "Category");

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }

        #endregion

        #region Subcategories


        public IActionResult SubCategories(Guid categoryId)
        {
            var subcat = new SubCategory
            {
                CategoryId = categoryId
            };
            return View(subcat);

        }

        public IActionResult AddSubCategory(Guid categoryId)
        {
            SubCategoryDto subCategory = new SubCategoryDto { CategoryId = categoryId };
            return View(subCategory);
        }

        [HttpPost]
        public IActionResult AddSubCategory(SubCategoryDto subCategory)
        {
            subCategory.PhotoPath = "";
            subCategory.Category = new Category();
            try
            {
                var result = HttpService.RequestWithFile<SubCategoryDto>(User.FindFirst("token")?.Value!, HttpType.Post, "Category/sub", subCategory);

                if (result.code != 200)
                {
                    ModelState.AddModelError("", "Istek Sırasında Hata Olustu Guncellenemedi...");
                    //ModelState.AddModelError("", result.message);

                    return View(new SubCategoryDto { CategoryId = subCategory.CategoryId, Description = subCategory.Description});
                }

                var data = JsonConvert.DeserializeObject<SubCategory>(JsonConvert.SerializeObject(result.data));


                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Alt Kategori Başarıyla Eklendi", SweetAlertIcon.success));

                return RedirectToAction("SubCategories", "Category", new { categoryId = subCategory.CategoryId });

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }

        public IActionResult EditSubCategory(Guid subCategoryId)
        {
            FileOpsHelper fileOpsHelper = new FileOpsHelper();
            try
            {

                var result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Category/sub/" + subCategoryId);

                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }

                var data = JsonConvert.DeserializeObject<SubCategoryDto>(JsonConvert.SerializeObject(result.data));
                return View(data);

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }

        }
        
        [HttpPost]
        public IActionResult EditSubCategory(SubCategoryDto subCategory)
        {
            try
            {
                var result = HttpService.RequestWithFile<SubCategoryDto>(User.FindFirst("token")?.Value!, HttpType.Put, "Category/sub", subCategory);

                if (result.code != 200)
                {
                    ModelState.AddModelError("", "Istek Sırasında Hata Olustu Guncellenemedi...");

                    return View(new SubCategoryDto());
                }

                var data = JsonConvert.DeserializeObject<SubCategory>(JsonConvert.SerializeObject(result.data));


                //Sweetalert fırlatır genel olarak bunu kullanabilrim
                TempData["Alert"] = JsonConvert.SerializeObject(new AlertMessage("Başarılı", "Alt Kategori Başarıyla Eklendi", SweetAlertIcon.success));

                return RedirectToAction("SubCategories", "Category", new { categoryId = subCategory.CategoryId });

            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }

        }


        #endregion

        #region Api Endpoints
        //API
        [HttpGet]
        public IActionResult GetCategories()
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "category/mycategories/");
                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }


                var data = JsonConvert.DeserializeObject<List<Category>>(JsonConvert.SerializeObject(result.data));



                return Json(data);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }
        [HttpGet]
        public IActionResult GetMySubCategories(Guid categoryId)
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Get, "Category/sub/MySubCategories/" + categoryId);
                if (result.code != 200)
                {
                    return RedirectToAction("Error", "Pages", new ErrorModel(400, "Istek Sırasında Hata Olustu..."));
                }


                var data = JsonConvert.DeserializeObject<List<SubCategory>>(JsonConvert.SerializeObject(result.data));



                return Json(data);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Pages", new ErrorModel(400, ex.Message));

            }
        }


        [HttpDelete]
        public IActionResult DeleteSubCategory(Guid subCatId)
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Delete, "Category/sub/" + subCatId);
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
     
        [HttpDelete]
        public IActionResult DeleteCategory(Guid categoryId)
        {
            Result result;
            try
            {
                result = HttpService.Request(User.FindFirst("token")?.Value!, HttpType.Delete, "Category/" + categoryId);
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
