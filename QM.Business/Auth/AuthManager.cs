using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using QM.Core.Helpers;
using QM.Core.Models;
using QM.Core.Models.Security;
using QM.Data.Repository.IRepository;
using QM.Models;
using QM.Models.VMs;

namespace QM.Business.Auth
{
    public class AuthManager
    {
        private readonly IUnitOfWork _unit;

        public AuthManager(IUnitOfWork unit)
        {
            _unit = unit;
        }
        public string Token(LoginVm loginVm)
        {
            try
            {
                var user = _unit.UserRepository.GetFirstOrDefault(x => x.UserName == loginVm.UserName);
                if (user == null)//kullanıcı Mevcut değilse
                {
                    throw new Exception("Kullanici bulunamadı");
                }
                var userRole = _unit.RoleDetailRepository.GetFirstOrDefault(x => x.UserId == user.UserId, includeProperties:"Role"); 

                
                if (SecurityHelper.Decrypt(user.Password) != loginVm.Password)
                {
                    throw new Exception("Hatalı Şifre");
                }
                else
                {
                    //var generateToken = GenerateAccessToken(user.UserId.ToString(), user.UserName, user.user, user.klnc_soyadi, "user");
                    // Create user claims
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Role, userRole == null ? "user" : userRole.Role.Name.ToLower()),
                        new Claim("user_id", user.UserId.ToString().ToLower()),
                        new Claim("company_id", user.CompanyId.ToString()),
                        
                    };

                    // JWT'nin oluşturulması
                    var issuer = JwtModel.Issuer;
                    var audience = JwtModel.Audience;
                    var key = Encoding.ASCII.GetBytes(JwtModel.Key);

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(claims),
                        Expires = DateTime.UtcNow.AddHours(12),
                        Issuer = issuer,
                        Audience = audience,
                        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha512Signature)
                    };

                    var tokenHandler = new JwtSecurityTokenHandler();
                    var secToken = tokenHandler.CreateToken(tokenDescriptor);

                  

                    var token = new JwtSecurityTokenHandler().WriteToken(secToken as JwtSecurityToken);
                    var encryptedToken = SecurityHelper.Encrypt(token);

                    return encryptedToken;
                }

            }
            catch (Exception ex)
            {
                throw new Exception("HATA: AuthManager.Token()", ex);
            }
            finally
            {
                GC.Collect();
            }
        }



        #region LOGICS
        // Generating token based on user information
        private JwtSecurityToken GenerateAccessToken(string kullaniciId, string kullaniciSicilNo, string kulaniciAdi, string kullaniciSoyadi, string role)
        {
            // Create user claims
            var claims = new List<Claim>
            {
               // new Claim(ClaimTypes.Name, kullaniciAdi),
                new Claim("kullanici_id", kullaniciId),
                new Claim("kullanici_sicil_no", kullaniciSicilNo),
                new Claim("kullanici_adi", kulaniciAdi),
                new Claim("kullanici_soyadi", kullaniciSoyadi),
                new Claim(ClaimTypes.Role, role)
            };

            // JWT'nin oluşturulması
            var issuer = JwtModel.Issuer;
            var audience = JwtModel.Audience;
            var key = Encoding.ASCII.GetBytes(JwtModel.Key);


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(6),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials
                (new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha512Signature)
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            var stringToken = tokenHandler.WriteToken(token);



            return token as JwtSecurityToken;
        }
        #endregion

    }
}
