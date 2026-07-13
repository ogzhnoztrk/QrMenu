using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Business
{
    public class RoleManager
    {
        private readonly IUnitOfWork _unit;

        public RoleManager(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void AddRole(Role role)
        {
            try
            {
                _unit.RoleRepository.Add(role);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: RoleManager.AddRole()", ex);
            }
        }
        public void UpdateRole(Role role)
        {
            try
            {
                _unit.RoleRepository.Update(role);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: RoleManager.UpdateRole()", ex);
            }
        }
        public IEnumerable<Role> GetAllRoles()
        {
            try
            {
                
                return _unit.RoleRepository.GetAll();
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: RoleManager.GetAllRoles()", ex);
            }
        }
        
        public void AddRoleToUser(Guid userId, Guid roleId)
        {
            try
            {
                var hasRole = _unit.RoleDetailRepository.GetFirstOrDefault(x=>x.UserId == userId);

                if (hasRole != null)
                {
                    throw new Exception("Kullanıcının Rolu var");
                }
                else
                {
                    RoleDetail roleDetail = new RoleDetail(roleId, userId);
                  
                    _unit.RoleDetailRepository.Add(roleDetail);
                }

                   
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: RoleManager.AddRoleToUser()", ex);
            }
        }
        public void UpdateRoleDetailFromUser(Guid userId, Guid roleId)
        {
            try
            {
                var hasRole = _unit.RoleDetailRepository.GetFirstOrDefault(x => x.UserId == userId);

                if (hasRole == null)
                {
                    throw new Exception("Kullanıcının Rolu bulunamadı");
                }
                else
                {
                    RoleDetail roleDetail = new RoleDetail
                    {
                        RoleDetailId = hasRole.RoleDetailId,
                        RoleId = roleId,
                        UserId = hasRole.UserId
                    };
                    _unit.RoleDetailRepository.Update(roleDetail);
                }


            }
            catch (Exception ex)
            {

                throw new Exception("HATA: RoleManager.UpdateRoleDetailFromUser()", ex);
            }
        }
    
    }
}
