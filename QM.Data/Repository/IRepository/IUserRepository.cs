using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QM.Core.DataAccess.Repository; 
using QM.Models;
namespace QM.Data.Repository.IRepository
{
    public interface IUserRepository : IRepository<User>
    {
        void AddUserWithRole(User user, RoleDetail roleDetail);
        void UpdateWithRole(User user, RoleDetail roleDetail);

    }
}
