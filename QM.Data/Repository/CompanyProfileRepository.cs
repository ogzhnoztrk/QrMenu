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
    public class CompanyProfileRepository : SqlRepositoryBase<CompanyProfile>, ICompanyProfileRepository
    {
        private readonly ApplicationDbContext _db;

        public CompanyProfileRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public CompanyProfile GetFirstOrDefaultWithCompanyId_Dapper(Guid companyId)
        {
            try
            {
                using (var conn = new SqlConnection(SqlConConf.SqlConnectionString))
                {
                    var query = @"select * from CompanyProfile where CompanyId = @companyId";
                    var companyProfile = conn.QueryFirstOrDefault<CompanyProfile>(query, new { companyId = companyId });
                    return companyProfile;
                }
            }
            catch (Exception ex)
            {

                throw new Exception("Veritabanı tarafında hata oluştu");
            }
        }
    }
}
