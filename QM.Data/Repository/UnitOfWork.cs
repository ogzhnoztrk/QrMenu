using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QM.Core.DataAccess.Repository;
using QM.Data.Context;
using QM.Data.Repository.BaseRepositories;
using QM.Data.Repository.IRepository;

namespace QM.Data.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private static ApplicationDbContext _db;

         public IUserRepository UserRepository{ get; private set; }
         public IRoleRepository RoleRepository{ get; private set; }
         public IRoleDetailRepository RoleDetailRepository { get; private set; }
         public ICompanyRepository CompanyRepository{ get; private set; }
         public ICategoryRepository CategoryRepository{ get; private set; }
         public ISubCategoryRepository SubCategoryRepository { get; private set; }
         public IProductRepository ProductRepository { get; private set; }

        public ICompanyThemeRepository CompanyThemeRepository { get; }
        public IThemeRepository ThemeRepository { get; }
        public ICompanyProfileRepository CompanyProfileRepository{ get; }


        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            UserRepository = new UserRepository(_db);
            RoleRepository = new RoleRepository(_db);
            RoleDetailRepository = new RoleDetailRepository(_db);

            CompanyRepository = new CompanyRepository(_db);
            CategoryRepository = new CategoryRepository(_db);
            SubCategoryRepository = new SubCategoryRepository(_db);
            ProductRepository = new ProductRepository(_db);

            ThemeRepository = new ThemeRepository(_db);
            CompanyThemeRepository = new CompanyThemeRepository(_db);
            CompanyProfileRepository = new CompanyProfileRepository(_db);
   
        }
        public static IRepository<T> GetRepository<T>() where T : class
        {
            //return new Repository<T>(_db);
            return new SqlRepositoryBase<T>(_db);
        }
        public void Save()
        {
            _db.SaveChanges();
        }
        public async Task<int> SaveAsync()
        {
            var result = await _db.SaveChangesAsync();
            return result;
        }

    }
}