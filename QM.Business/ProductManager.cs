using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.DependencyModel.Resolution;
using Microsoft.IdentityModel.Tokens;
using QM.Core.Helpers;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Business
{
    public class ProductManager
    {
        private readonly IUnitOfWork _unit;

        public ProductManager(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void AddProduct(ProductDto entity, Guid companyId)
        {
            try
            {
                var products = _unit.ProductRepository.GetAll(x => x.SubCategoryId == entity.SubCategoryId).ToList();
                var isExistProduct = products.Find(x => x.Name == entity.Name);
                if (isExistProduct != null)
                {
                    throw new Exception("bu urun zaten Mevcut");
                }

                FileOpsHelper fileOpsHelper = new FileOpsHelper();

                if (entity.DisplayOrder is null || entity.DisplayOrder == 0)
                {
                    var lastRecord = _unit.ProductRepository.GetLastByOrder(x => x.SubCategoryId == entity.SubCategoryId, x => x.DisplayOrder);
                    var newDisplayOrder = 1;
                    if (lastRecord != null)
                    {
                        newDisplayOrder = lastRecord.DisplayOrder.Value + 1;
                    }

                    entity.DisplayOrder = newDisplayOrder;
                }
                var product = new Product();
                if (entity.SubCategoryId != null)
                {
                    product = new Product
                    {
                        ProductId = Guid.NewGuid(),
                        SubCategoryId = entity.SubCategoryId,
                        Name = entity.Name,
                        Description = entity.Description,
                        Price = entity.Price,
                        DiscountRate = entity.DiscountRate,
                        PhotoPath = entity.PhotoPath,
                        DisplayOrder = entity.DisplayOrder,
                        IsFavorite = entity.IsFavorite,
                        
                    };
                }
                //sadece kategori ekleme
                else if (entity.CategoryId != null)
                {
                    if (entity.SubCategoryId == null)
                    {
                        product = new Product
                        {
                            ProductId = Guid.NewGuid(),
                            //SubCategoryId = entity.SubCategoryId, //null
                            CategoryId = entity.CategoryId,
                            Name = entity.Name,
                            Description = entity.Description,
                            Price = entity.Price,
                            DiscountRate = entity.DiscountRate,
                            PhotoPath = entity.PhotoPath,
                            DisplayOrder = entity.DisplayOrder,
                            IsFavorite = entity.IsFavorite,

                        };
                    }
                }

                if (entity.photo != null)
                {
                    var fileOps = fileOpsHelper.UploadFileAsync(entity.photo, $"{companyId}/Product", product.ProductId.ToString());
                    product.PhotoPath = fileOps.Result;
                    fileOps.Wait();
                }

                EnsureSubCategoryBelongsToCompany(product, companyId);
                _unit.ProductRepository.Add(product);

            }
            catch (Exception ex)
            {

                throw new Exception("HATA:", ex);
            }
        }

        public void UpdateProduct(ProductDto entity, Guid companyId)
        {
            try
            {
                FileOpsHelper fileOpsHelper = new FileOpsHelper();
                var product = _unit.ProductRepository.GetFirstOrDefault(x => x.ProductId == entity.ProductId);
                if (entity.DisplayOrder is null || entity.DisplayOrder == 0)
                {
                    var lastRecord = _unit.ProductRepository.GetLastByOrder(x => x.SubCategoryId == entity.SubCategoryId, x => x.DisplayOrder, descending:true);
                    var newDisplayOrder = 1;
                    if (lastRecord != null)
                    {
                        newDisplayOrder = lastRecord.DisplayOrder.Value + 1;
                    }

                    entity.DisplayOrder = newDisplayOrder;
                }

                if (entity.SubCategoryId != null)
                {
                    product.CategoryId = null;
                    product.ProductId = entity.ProductId;
                    product.SubCategoryId = entity.SubCategoryId;
                    product.Name = entity.Name;
                    product.Description = entity.Description;
                    product.Price = entity.Price;
                    product.DiscountRate = entity.DiscountRate;
                    if (entity.PhotoPath != null)
                    {
                        product.PhotoPath = entity.PhotoPath;
                    }
                    product.DisplayOrder = entity.DisplayOrder;
                    product.IsFavorite = entity.IsFavorite;
                }
                //sadece kategori ekleme
                else if (entity.CategoryId != null)
                {
                    if (entity.SubCategoryId == null)
                    {
                        product.ProductId = entity.ProductId;
                        product.SubCategoryId = null; //null
                        product.CategoryId = entity.CategoryId;
                        product.Name = entity.Name;
                        product.Description = entity.Description;
                        product.Price = entity.Price;
                        product.DiscountRate = entity.DiscountRate;
                        if (entity.PhotoPath != null)
                        {
                            product.PhotoPath = entity.PhotoPath;
                        }
                        
                        product.DisplayOrder = entity.DisplayOrder;
                        product.IsFavorite = entity.IsFavorite;

                    }
                }



                if (entity.photo != null)
                {
                    var fileOps = fileOpsHelper.UploadFileAsync(entity.photo, $"{companyId}/Product", product.ProductId.ToString());
                    product.PhotoPath = fileOps.Result;
                    fileOps.Wait();
                }

                EnsureSubCategoryBelongsToCompany(product, companyId);
                _unit.ProductRepository.Update(product);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ProductManager.UpdateProduct()", ex);
            }
        }



        public void DeleteProduct(Guid productId, Guid companyId)
        {
            FileOpsHelper fileOpsHelper = new FileOpsHelper();

            try
            {
                var entity = _unit.ProductRepository.GetFirstOrDefault(x => x.ProductId == productId);

                if (!entity.PhotoPath.IsNullOrEmpty())
                {
                    fileOpsHelper.DeleteFileFromPath(Path.Combine(entity.PhotoPath));
                }


                EnsureSubCategoryBelongsToCompany(entity, companyId);

                _unit.ProductRepository.Remove(entity);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ProductManager.DeleteProduct()", ex);
            }
        }
        public Product GetProduct(Guid productId, Guid companyId)
        {
            try
            {
                var entity = _unit.ProductRepository.GetFirstOrDefault(x => x.ProductId == productId);
                EnsureSubCategoryBelongsToCompany(entity, companyId);
                return entity;

            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ProductManager.GetProduct()", ex);
            }
        }

        public IEnumerable<Product> GetAllProducts(Guid companyId)
        {
            try
            {
                //company id ye gore kategorileri getir
                //var iscategoriesExist = _unit.CategoryRepository.GetAll(x=>x.CompanyId == companyId).IsNullOrEmpty();
                //if (!iscategoriesExist)
                //    throw new Exception("Kategori Yok");
                var categories = _unit.CategoryRepository.GetAll(x => x.CompanyId == companyId);
                //kategorilere ait altkategorileri getir
                List<SubCategory> subCategories = new List<SubCategory>();
                List<Product> products = new List<Product>();

                foreach (var category in categories)
                {
                    var subCategoriesTemp = _unit.SubCategoryRepository.GetAll(x => x.CategoryId == category.CategoryId);
                    subCategories.AddRange(subCategoriesTemp);
                    var productsTemp = _unit.ProductRepository.GetAll(x => x.CategoryId == category.CategoryId, includeProperties:"Category");
                    if(productsTemp.Count > 0)
                        products.AddRange(productsTemp);
                }

                //alt kategorilere ait ürünleri getir
                foreach (var subCategory in subCategories)
                {
                    var productsTemp = _unit.ProductRepository.GetAll(x => x.SubCategoryId == subCategory.SubCategoryId);
                    products.AddRange(productsTemp);

                }
                return products;



            }
            catch (Exception ex)
            {

                throw new Exception("HATA: ProductManager.GetProduct()", ex);
            }
        }





        #region Logics
        private void EnsureSubCategoryBelongsToCompany(Product entity, Guid companyId)
        {
            var subCat = _unit.SubCategoryRepository.GetFirstOrDefault(x => x.SubCategoryId == entity.SubCategoryId, includeProperties: "Category");
            var company = _unit.CategoryRepository.GetFirstOrDefault(x => x.CompanyId == companyId, includeProperties: "Company").Company;
            if (company == null)
                throw new Exception("Alt Kategori şirkete tanımlı değil");
        }
        #endregion

    }
}
