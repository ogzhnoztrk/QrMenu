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
    public class CompanyThemeRepository : SqlRepositoryBase<CompanyTheme>, ICompanyThemeRepository
    {
        private readonly ApplicationDbContext _db;

        public CompanyThemeRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public CompanyTheme GetFirstOrDefaultWithSubDomain_Dapper(string subDomainName)
        {
            try
            {
                using (var conn = new SqlConnection(SqlConConf.SqlConnectionString))
                {
                    var sql = @"
                                SELECT 
                                    ct.CompanyThemeId,
                                    ct.SubDomainName,
                                    ct.ThemeId,
                                    ct.CompanyId,

                                    t.ThemeId,
                                    t.Name,

                                    c.CompanyId,
                                    c.Name,
                                    c.Address,
                                    c.Phone,
                                    c.ActivateDate

                                FROM CompanyThemes ct
                                INNER JOIN Companies c ON c.CompanyId = ct.CompanyId
                                INNER JOIN Themes t ON t.ThemeId = ct.ThemeId
                                WHERE ct.SubDomainName = @subDomainName";

                    var companyTheme = conn.Query<CompanyTheme, Theme, Company, CompanyTheme>(
                                         sql,
                                         (ct, theme, company) =>
                                         {
                                             ct.Theme = theme;
                                             ct.Company = company;
                                             return ct;
                                         },
                                         new { subDomainName },
                                         splitOn: "ThemeId,CompanyId"
                                     ).FirstOrDefault();
                    return companyTheme;
                }
            }
            catch (Exception ex)
            {

                throw new Exception("Veritabanı Tarafında Hata");
            }

        }
    }
}
