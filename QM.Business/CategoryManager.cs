using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Protocols.Configuration;
using Microsoft.IdentityModel.Tokens;
using QM.Core.Helpers;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Business
{
    public class CategoryManager
    {
       
        private readonly IUnitOfWork _unit;

        public CategoryManager(IUnitOfWork unit)
        {
            _unit = unit;
        }
  
        #region Categories
        public void AddCategory(CategoryDto entity, Guid companyId)
        {
            try
            {
                FileOpsHelper fileOpsHelper = new FileOpsHelper();
                var categoryId = Guid.NewGuid();
                if (entity.photo != null)
                {
                    var fileOps = fileOpsHelper.UploadFileAsync(entity.photo, Path.Combine($"{companyId}", "Category"), categoryId.ToString());
                    entity.PhotoPath = fileOps.Result;
                    fileOps.Wait();
                }

                if (entity.DisplayOrder is null || entity.DisplayOrder == 0)
                {
                    var lastRecord = _unit.CategoryRepository.GetLastByOrder(x => x.CompanyId == companyId, x => x.DisplayOrder);
                    var newDisplayOrder = 1;
                    if (lastRecord != null)
                    {
                        newDisplayOrder = lastRecord.DisplayOrder.Value + 1;
                    }

                    entity.DisplayOrder = newDisplayOrder;
                }
      
                Category category = new Category
                {
                    CompanyId = companyId,
                    Description = entity.Description,
                    CategoryId = categoryId,
                    PhotoPath = entity.PhotoPath,
                    DisplayOrder = entity.DisplayOrder,
                };

                var hasCategory = _unit.CategoryRepository.GetFirstOrDefault(x => x.Description == entity.Description);
                if (hasCategory != null)
                {
                    throw new Exception("Bu Kategori Mevcut");
                }
                else
                {
                    _unit.CategoryRepository.Add(category);
                }
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: CategoryManager.AddCategory()", ex);
            }
        }
        public void UpdateCategory(CategoryDto entity, Guid companyId)
        {
            try
            {

                FileOpsHelper fileOpsHelper = new FileOpsHelper();

                if (entity.photo != null)
                {
                    var fileOps = fileOpsHelper.UploadFileAsync(entity.photo, Path.Combine($"{companyId}", "Category"), entity.CategoryId.ToString());
                    entity.PhotoPath = fileOps.Result;
                    fileOps.Wait();
                }

                if (entity.DisplayOrder is null || entity.DisplayOrder == 0)
                {
                    var lastRecord = _unit.CategoryRepository.GetLastByOrder(x => x.CompanyId == entity.CompanyId, x => x.DisplayOrder);
                    var newDisplayOrder = 1;
                    if (lastRecord != null)
                    {
                        newDisplayOrder = lastRecord.DisplayOrder.Value + 1;
                    }

                    entity.DisplayOrder = newDisplayOrder;
                }
                var category = new Category
                {
                    CategoryId = entity.CategoryId,
                    Description = entity.Description,
                    PhotoPath = entity.PhotoPath,
                    CompanyId = companyId,
                    DisplayOrder = entity.DisplayOrder,
                };


                _unit.CategoryRepository.Update(category);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: CategoryManager.UpdateCategory()", ex);
            }
        }
        public Category GetCategory(Guid categoryId, Guid companyId)
        {
            try
            {
                var category = _unit.CategoryRepository.GetFirstOrDefault(x => x.CategoryId == categoryId);

                if (category.CompanyId != companyId)
                {
                    throw new Exception("HATA: bu firmaya ait olmayanId");
                }

                return category;
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CategoryManager.GetCategory()", ex);
            }
        }

        public IEnumerable<Category> MyCategories(Guid companyId)
        {
            try
            {
                var categories = _unit.CategoryRepository.GetAll(x => x.CompanyId == companyId).OrderBy(x => x.DisplayOrder).ToList();
                return categories;
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CategoryManager.GetAll()", ex);
            }
        }

        public void DeleteCategory(Guid id, Guid companyId)
        {
            try
            {
                FileOpsHelper fileOpsHelper = new FileOpsHelper();
                var category = _unit.CategoryRepository.GetFirstOrDefault(x => x.CategoryId == id);

                if (category.CompanyId == companyId)
                {
                    //kategori foto silinecek
                    if (!category.PhotoPath.IsNullOrEmpty())
                        fileOpsHelper.DeleteFileFromPath(category.PhotoPath);


                    //alt kategoriler silinecek
                    var subCategories = _unit.SubCategoryRepository.GetAll(x=>x.CategoryId == category.CategoryId);
                    foreach (var subCategory in subCategories)
                    {
                        if (!subCategory.PhotoPath.IsNullOrEmpty())
                        {
                            fileOpsHelper.DeleteFileFromPath(subCategory.PhotoPath);
                        }
                    }

                    //urunler getirilecek
                    var products = new List<Product>();
                    foreach (var subCategory in subCategories)
                    {
                        var productsTemp = _unit.ProductRepository.GetAll(x => x.SubCategoryId == subCategory.SubCategoryId);
                        products.AddRange(productsTemp);

                    }
                    // urunler silinecek
                    foreach (var product in products)
                    {
                        if (!product.PhotoPath.IsNullOrEmpty())
                        {
                            fileOpsHelper.DeleteFileFromPath(product.PhotoPath);
                        }
                    }

                    _unit.CategoryRepository.Remove(category);



                }


            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CategoryManager.DeleteCategory()", ex);
            }finally
            {
                GC.Collect();
            }
        }

        #endregion


        #region SubCategory
        public void AddSubCategory(SubCategoryDto entity, Guid companyId)
        {
            try
            {
                var category = _unit.CategoryRepository.GetFirstOrDefault(x => x.CategoryId == entity.CategoryId);

                var subCategories = _unit.SubCategoryRepository.GetAll(x => x.CategoryId == entity.CategoryId).ToList();
                if (subCategories.Count != 0)
                {
                    var hasSubCategory = subCategories.Find(x => x.Description == entity.Description);

                    if (hasSubCategory != null)
                        throw new Exception("Bu Alt Kategori Mevcut");
                }


                var categories = _unit.CategoryRepository.GetAll(x => x.CompanyId == companyId).ToList();
                if (categories.Find(x => x.CategoryId == entity.CategoryId) == null)
                    throw new Exception("Kategorisi Bu Firmaya Tanimli Değil");

                //verinin eklenmesi
                if (entity.DisplayOrder is null || entity.DisplayOrder == 0)
                {
                    var lastRecord = _unit.SubCategoryRepository.GetLastByOrder(x => x.CategoryId == entity.CategoryId, x => x.DisplayOrder);
                    var newDisplayOrder = 1;
                    if (lastRecord != null)
                    {
                        newDisplayOrder = lastRecord.DisplayOrder.Value + 1;
                    }
                    
                    entity.DisplayOrder = newDisplayOrder;
                }
                SubCategory subCategory = new SubCategory
                {
                    
                    Category = entity.Category,
                    CategoryId = entity.CategoryId,
                    Description = entity.Description,
                    PhotoPath = entity.PhotoPath,
                    SubCategoryId = Guid.NewGuid(),
                    DisplayOrder = entity.DisplayOrder
                };
                FileOpsHelper fileOpsHelper = new FileOpsHelper();
                if (entity.photo != null)
                {
                    
                    var fileOps = fileOpsHelper.UploadFileAsync(entity.photo, Path.Combine($"{companyId}", "SubCategory"), subCategory.SubCategoryId.ToString());
                    subCategory.PhotoPath = fileOps.Result;
                    fileOps.Wait();
                }

               
                _unit.SubCategoryRepository.Add(subCategory);




            }
            catch (Exception ex)
            {

                throw new Exception("HATA: CategoryManager.AddSubCategory()", ex);
            }
        }
        public void UpdateSubCategory(SubCategoryDto entity, Guid companyId)
        { 
            try
            {
                if (entity.DisplayOrder is null || entity.DisplayOrder == 0)
                {
                    var lastRecord = _unit.SubCategoryRepository.GetLastByOrder(x => x.CategoryId == entity.CategoryId, x => x.DisplayOrder);
                    var newDisplayOrder = 1;
                    if (lastRecord != null)
                    {
                        newDisplayOrder = lastRecord.DisplayOrder.Value + 1;
                    }

                    entity.DisplayOrder = newDisplayOrder;
                }
                var subCategory = _unit.SubCategoryRepository.GetFirstOrDefault(x => x.SubCategoryId == entity.SubCategoryId);
                subCategory.Description = entity.Description;
                subCategory.PhotoPath = entity.PhotoPath;
                subCategory.DisplayOrder = entity.DisplayOrder;
               
               

                var categories = _unit.CategoryRepository.GetAll(x => x.CompanyId == companyId).ToList();
                if (categories.Find(x => x.CategoryId == subCategory.CategoryId) == null)
                    throw new Exception("Kategorisi Bu Firmaya Tanimli Değil");
                
                //verinin eklenmesi
                FileOpsHelper fileOpsHelper = new FileOpsHelper();

                if (entity.photo != null)
                {
                    var fileOps = fileOpsHelper.UploadFileAsync(entity.photo, Path.Combine($"{companyId}", "SubCategory"), entity.SubCategoryId.ToString());
                    subCategory.PhotoPath = fileOps.Result;
                    fileOps.Wait();
                }


                _unit.SubCategoryRepository.Update(subCategory);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: CategoryManager.UpdateSubCategory()", ex);
            }
        }
        public SubCategory GetSubCategory(Guid subCatId, Guid companyId)
        {
            try
            {
                var categories = _unit.CategoryRepository.GetAll(x => x.CompanyId == companyId).ToList();
                var subCategory = _unit.SubCategoryRepository.GetFirstOrDefault(x => x.SubCategoryId == subCatId);
                if (categories.Find(x => x.CategoryId == subCategory.CategoryId) == null)
                    throw new Exception("Kategorisi Bu Firmaya Tanimli Değil");

                return subCategory;
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CategoryManager.GetCategory()", ex);
            }
        }
        public List<SubCategory> GetAllSubCategories(Guid companyId)
        {
            try
            {
                var categories = _unit.CategoryRepository.GetAll(x => x.CompanyId == companyId);
                List<SubCategory> subCategories = new List<SubCategory>();
                foreach (var category in categories)
                {
                    var subsFromCategories = _unit.SubCategoryRepository.GetAll(x=> x.CategoryId == category.CategoryId);
                    subCategories.AddRange(subsFromCategories);
                }
                return subCategories;
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CategoryManager.GetAllSubCategories()", ex);
            }
        }
        public IEnumerable<SubCategory> MySubCategories(Guid companyId, Guid categoryId)
        {
            try
            {
                var category = _unit.CategoryRepository.GetFirstOrDefault(x => x.CategoryId == categoryId);
                var subCategories = _unit.SubCategoryRepository.GetAll(x => x.CategoryId == categoryId);
                //if (category.Find(x => x.CategoryId == subCategory.CategoryId) == null)
                //    throw new Exception("Kategorisi Bu Firmaya Tanimli Değil");
                if (subCategories.Count != 0)
                {
                    if (category.CategoryId != subCategories.First().CategoryId)
                    
                        throw new Exception("Kategorisi Bu Firmaya Tanimli Değil Veya Seçilen Kategorinin Altında Değil");
                    
                }
               
                return subCategories.OrderBy(x=>x.DisplayOrder);
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CategoryManager.GetCategory()", ex);
            }
        }

        public IEnumerable<SubCategory> GetAllSubCategories(Guid categoryId, Guid companyId)
        {
            try
            {
                if ((_unit.CategoryRepository.GetFirstOrDefault(x => x.CompanyId == companyId))== null)
                {
                    throw new Exception("Kategorisi Bu Firmaya Tanimli Değil");

                }
                return _unit.SubCategoryRepository.GetAll(x=>x.CategoryId == categoryId);
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CategoryManager.GetAll()", ex);
            }
        }

        public void DeleteSubCategory(Guid subCatid, Guid companyId)
        {
            try
            {
                var subCategory = _unit.SubCategoryRepository.GetFirstOrDefault(x => x.SubCategoryId == subCatid);
                var category = _unit.CategoryRepository.GetFirstOrDefault(x=>x.CategoryId == subCategory.CategoryId, includeProperties:"Company");
                if (category != null) 
                {
                    if (category.CompanyId == companyId)
                    {
                        if (!subCategory.PhotoPath.IsNullOrEmpty())
                        {
                            FileOpsHelper fileOpsHelper = new FileOpsHelper();
                            var products = _unit.ProductRepository.GetAll(x => x.SubCategoryId == subCatid);
                            foreach (var product in products)
                            {
                                if (!product.PhotoPath.IsNullOrEmpty())
                                {
                                    fileOpsHelper.DeleteFileFromPath(product.PhotoPath);
                                }
                            }
                            
                            fileOpsHelper.DeleteFileFromPath(subCategory.PhotoPath);
                        }
                        _unit.SubCategoryRepository.Remove(subCategory);
                    }
                    else
                    {
                        throw new Exception("Alt Kategori Bu Firmaya Tanimli Değil");

                    }
                }
                else
                {
                    throw new Exception("Alt KategoriTanimli Değil");

                }
            }
            catch (Exception ex)
            {
                throw new Exception("HATA: CategoryManager.DeleteCategory()", ex);
            }
        }


        #endregion


    }
}
