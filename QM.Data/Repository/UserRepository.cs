using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QM.Data.Context;
using QM.Data.Repository.BaseRepositories;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Data.Repository
{
    public class UserRepository : SqlRepositoryBase<User>, IUserRepository
    {
        private readonly ApplicationDbContext _db;

        public UserRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void AddUserWithRole(User user, RoleDetail roleDetail)
        {
            try
            {
                _db.Users.Add(user);

                //RoleDetail roleDetail = new RoleDetail();
                //roleDetail.UserId = user.UserId;
                //roleDetail.RoleId = roleId;

                _db.RoleDetails.Add(roleDetail);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: UserRepository.AddUserWithRole()", ex);
            }
        }

        public void UpdateWithRole(User user, RoleDetail roleDetail)
        {
            try
            {
                _db.Users.AttachRange(user);
                _db.Users.Entry(user).State = EntityState.Modified;
                _db.SaveChanges();

                _db.RoleDetails.AttachRange(roleDetail);
                _db.RoleDetails.Entry(roleDetail).State = EntityState.Modified;


                _db.SaveChanges();

            }
            catch (Exception ex)
            {
                throw new Exception($"Hata: sql", ex);
            }
            finally { GC.Collect(); }
        }
    }
}
