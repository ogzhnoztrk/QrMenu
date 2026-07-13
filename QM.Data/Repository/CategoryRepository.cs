using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using QM.Core.DataAccess;
using QM.Data.Context;
using QM.Data.Repository.BaseRepositories;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Data.Repository
{
    public class CategoryRepository : SqlRepositoryBase<Category>, ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public IEnumerable<Category> GetAllByCompanyIdAsc_Dapper(Guid companyId)
        {
            try
            {
                using (var conn = new SqlConnection(SqlConConf.SqlConnectionString))
                {
                    var query = @"select * from categories where CompanyId = @companyId order by DisplayOrder asc";

                    var categories = conn.Query<Category>(query, new {companyId = companyId});

                    return categories;

                }
            }
            catch (Exception)
            {

                throw new Exception("Veritabanı tarafında hata oluştu");
            }
        }
    }
}
