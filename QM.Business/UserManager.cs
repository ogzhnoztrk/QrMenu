using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using QM.Core.Helpers;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Business
{
    public class UserManager
    {
        private readonly IUnitOfWork _unit;

        public UserManager(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public void AddUserWithRole(UserInsertDto entity)
        {
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*[\W_]).{6,}$";

            try
            {
                var isExistUserName = _unit.UserRepository.GetFirstOrDefault(x=>x.UserName == entity.User.UserName);
                var isExistUserMail = _unit.UserRepository.GetFirstOrDefault(x=>x.UserName == entity.User.UserName);
                var isCompanyExist = _unit.CompanyRepository.GetFirstOrDefault(x => x.CompanyId == entity.User.CompanyId);
                bool isValid = Regex.IsMatch(entity.User.Password, pattern);
                if (!isValid)
                {
                    throw new Exception("Şifre minimum 6 haneli ve en az 1 küçük, büyük, özel karakter içermelidir.");

                }
                if (isCompanyExist == null)
                {
                    throw new Exception("Şirket Bulunamadı");
                }
                else if (isExistUserName != null)
                {
                    throw new Exception("Kullanıcı Adı Alınmış");

                }else if (isExistUserName != null)
                {
                    throw new Exception("Kullanıcı Adı Alınmış");

                }
                else if (entity.User.Password != entity.User.PasswordConfirm)
                {
                    throw new Exception("Şifreler uyuşmuyor!");

                }


                var userId = Guid.NewGuid();
                entity.User.UserId = userId;
                var roleDetail = new RoleDetail
                { 
                    RoleId = entity.RoleId,
                    UserId = userId,
                };
                entity.User.Password = SecurityHelper.Encrypt(entity.User.Password);
                _unit.UserRepository.AddUserWithRole(entity.User, roleDetail);

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        
        public void UpdateUserWithRole(UserInsertDto entity)
        {
            try
            {
                var isExistUserName = _unit.UserRepository.GetFirstOrDefault(x => x.UserName == entity.User.UserName);
                var isExistUserMail = _unit.UserRepository.GetFirstOrDefault(x => x.Email == entity.User.Email);
                var isCompanyExist = _unit.CompanyRepository.GetFirstOrDefault(x => x.CompanyId == entity.User.CompanyId);

                if (isCompanyExist == null)
                {
                    if (isCompanyExist.CompanyId != entity.User.CompanyId)
                    {
                        throw new Exception("Şirket Bulunamadı");
                    }
                    
                }
                else if (isExistUserName != null)
                {
                    if (isExistUserName.UserName != entity.User.UserName)
                    {
                    throw new Exception("Kullanıcı Adı Alınmış");

                    }

                }
                else if (isExistUserMail != null)
                {
                    if (isExistUserMail.Email != entity.User.Email)
                    {
throw new Exception("Mail Adı Alınmış");
                    }
                    

                }
                //else if (entity.User.Password != entity.User.PasswordConfirm)
                //{
                //    throw new Exception("Şifreler uyuşmuyor!");

                //}



                var user = _unit.UserRepository.GetFirstOrDefault(x => x.UserId == entity.User.UserId);
                user.Name = entity.User.Name;
                user.Surname = entity.User.Surname;
                user.Email = entity.User.Email;
                user.UserName = entity.User.UserName;
                user.CompanyId = entity.User.CompanyId;

                var roleDetail = _unit.RoleDetailRepository.GetFirstOrDefault(x => x.UserId == user.UserId);
                roleDetail.RoleId = entity.RoleId;
                




                _unit.UserRepository.UpdateWithRole(user, roleDetail);

            }
            catch (Exception ex)
            {

                throw new Exception("HATA: UserManager.AddUser()", ex);
            }
        }


        public UserInsertDto GetUserWithUserRole(Guid userId)
        {
            try
            {
                var user = _unit.UserRepository.GetFirstOrDefault(x => x.UserId == userId);
                var roleId = _unit.RoleDetailRepository.GetFirstOrDefault(x => x.UserId == user.UserId).RoleId;
                var roles = _unit.RoleRepository.GetAll().ToList();
                var companies = _unit.CompanyRepository.GetAll().ToList();

                UserInsertDto userInsertDto = new UserInsertDto 
                {
                    User = user,
                    RoleId = roleId,
                    Companies = companies,
                    Roles = roles
                };


                return userInsertDto;
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: Kullanıcı Rol İle Getirilirken Hata Olustu");
            }
        }
        public User GetUser(Guid id) 
        {
            try
            {
                return _unit.UserRepository.GetFirstOrDefault(x => x.UserId == id);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: UserManager.GetUser()", ex);
            }
        }   
        public IEnumerable<User> GetAllUsers()
        {
            try
            {
                return _unit.UserRepository.GetAll(includeProperties: "Company");
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: UserManager.GetAllUsers()", ex);
            }
        }
        public IEnumerable<UserDto> GetAllUsersDto()
        {
            try
            {
                var data = _unit.UserRepository.GetAll(includeProperties: "Company");

                var dto = data.Select(x=> new UserDto
                {
                    UserId = x.UserId,
                    UserName = x.UserName,
                    Company = x.Company,
                    CompanyId = x.CompanyId,
                    Email = x.Email,
                    Name = x.Name,
                    Surname = x.Surname,
                });


                return dto;
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: UserManager.GetAllUsers()", ex);
            }
        }
        
        public void UpdateUser(User user)
        {
            try
            {
                _unit.UserRepository.Update(user);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: UserManager.UpdateUser()", ex);
            }
        }

        public void DeleteUser(Guid userId)
        {
            try
            {
                var user = _unit.UserRepository.GetFirstOrDefault(x => x.UserId == userId);
                _unit.UserRepository.Remove(user);
            }
            catch (Exception ex)
            {

                throw new Exception("HATA: manager", ex);
            }
        }



    }
}
