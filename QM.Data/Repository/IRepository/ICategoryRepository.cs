using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QM.Models;

using QM.Core.DataAccess.Repository;
namespace QM.Data.Repository.IRepository
{
    public interface ICategoryRepository : IRepository<Category>
    {
        IEnumerable<Category> GetAllByCompanyIdAsc_Dapper(Guid companyId);
    }
}
