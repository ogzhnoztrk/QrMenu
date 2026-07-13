using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QM.Core.Helpers;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Business.Web
{
    public class WebContentManager
    {
        private readonly IUnitOfWork _unit;

        public WebContentManager(IUnitOfWork unit)
        {
            _unit = unit;
        }
        public CompanyTheme Me(string subDomain)
        {
            try
            {

                //return _unit.CompanyThemeRepository.GetFirstOrDefault(x => x.SubDomainName== subDomain, "Company,Theme");
                return _unit.CompanyThemeRepository.GetFirstOrDefaultWithSubDomain_Dapper(subDomain);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: Veri getirilirken hata oluştu.");

            }
        }
       
        public CompanyProfile CompanyProfile(Guid companyId)
        {
            try
            {
                var profile = _unit.CompanyProfileRepository.GetFirstOrDefaultWithCompanyId_Dapper(companyId);
                //var profile = _unit.CompanyProfileRepository.GetFirstOrDefault(x=>x.CompanyId == companyId);
                return profile;
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: Veri getirilirken hata oluştu.");

            }
        }
        public IEnumerable<Category> Categories(Guid companyId)
        {
            try
            {
                var categories = _unit.CategoryRepository.GetAllByCompanyIdAsc_Dapper(companyId);
                //var categories = _unit.CategoryRepository.GetAll(x => x.CompanyId == companyId).OrderBy(x => x.DisplayOrder);
                return categories;
            }
            catch (Exception ex)
            {
              
                throw new Exception("HATA: Veriler getirilirken hata oluştu.");

            }
        
        }
        public IEnumerable<SubCategory> SubCategories(Guid categoryId)
        {
            try
            {
                //var subCategories = _unit.SubCategoryRepository.GetAll(x => x.CategoryId == categoryId);
                var subCategories = _unit.SubCategoryRepository.GetAll(x=>x.CategoryId == categoryId, includeProperties:"Category").OrderBy(x => x.DisplayOrder);
                return subCategories;
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(ex.InnerException.ToString()))
                {
                    throw new Exception(ex.InnerException.ToString());

                }
                throw new Exception("HATA: Veriler getirilirken hata oluştu.");

            }
        }

        public IEnumerable<Product> Products(Guid subcategoryId)
        {
            try
            {


                //var subCategories = _unit.SubCategoryRepository.GetAll(x => x.CategoryId == categoryId, includeProperties: "Category").OrderBy(x => x.DisplayOrder);

                var products = _unit.ProductRepository.GetAll(x=>x.SubCategoryId == subcategoryId, "CategorySub").OrderBy(x => x.DisplayOrder);
                return products;
            }
            catch (Exception)
            {

                throw new Exception("HATA: Urunler Getirilken Hata Oluştu");
            }
        }
        public IEnumerable<Product> ProductsWithCategoryId(Guid categoryId)
        {
            try
            {
                //var subCategories = _unit.SubCategoryRepository.GetAll(x => x.CategoryId == categoryId, includeProperties: "Category").OrderBy(x => x.DisplayOrder);


                var products = _unit.ProductRepository.GetAll(x=>x.CategoryId == categoryId, "Category").OrderBy(x => x.DisplayOrder);
                return products;
            }
            catch (Exception)
            {

                throw new Exception("HATA: Urunler Getirilken Hata Oluştu");
            }
        }
        public IEnumerable<Product> GetAllFavoriteProduccts(Guid companyId)
        {
            try
            {
                var products = _unit.ProductRepository
                    .GetAll(
                        x => x.Category.CompanyId == companyId  ,includeProperties: "Category");

                return products;
            }
            catch (Exception ex)
            {

                throw;
            }
        }




    }
}
