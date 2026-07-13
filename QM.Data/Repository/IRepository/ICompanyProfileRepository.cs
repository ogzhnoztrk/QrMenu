
using QM.Models;

using QM.Core.DataAccess.Repository;
namespace QM.Data.Repository.IRepository
{
    public interface ICompanyProfileRepository : IRepository<CompanyProfile>
    {
        CompanyProfile GetFirstOrDefaultWithCompanyId_Dapper(Guid companyId);
    }
}
