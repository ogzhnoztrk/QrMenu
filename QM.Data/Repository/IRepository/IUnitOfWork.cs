using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using QM.Core.DataAccess.Repository; namespace QM.Data.Repository.IRepository
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository{ get; }
        IRoleRepository RoleRepository{ get; }
        IRoleDetailRepository RoleDetailRepository { get; }

        ICompanyRepository CompanyRepository{ get; }
        ICategoryRepository CategoryRepository{ get; }
        ISubCategoryRepository SubCategoryRepository { get; }
        IProductRepository ProductRepository { get; }
       
        ICompanyThemeRepository CompanyThemeRepository { get; }
        IThemeRepository ThemeRepository { get; }
        ICompanyProfileRepository CompanyProfileRepository{ get; }


        void Save();
        Task<int> SaveAsync();
    }
}