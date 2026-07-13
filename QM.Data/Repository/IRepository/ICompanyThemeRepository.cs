using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QM.Models;

using QM.Core.DataAccess.Repository;
namespace QM.Data.Repository.IRepository
{
    public interface ICompanyThemeRepository : IRepository<CompanyTheme>
    {
        CompanyTheme GetFirstOrDefaultWithSubDomain_Dapper(string SubDomainName);
    }
}
