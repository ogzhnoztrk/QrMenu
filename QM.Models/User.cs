using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace QM.Models
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; }

        [ForeignKey(nameof(Company))]
        public Guid CompanyId { get; set; }
        public Company? Company { get; set; }

        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }

        public string Password { get; set; }
        [NotMapped]
        [Compare("Password", ErrorMessage = "Şifreler uyuşmuyor")]
        public string PasswordConfirm { get; set; }

    }


    public class UserDto
    {
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
        public Company? Company { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }

    }

    public class UserInsertDto
    {
        public User User { get; set; }
        //eklme ekranında şirket seçimi için
        public List<Company>? Companies { get; set; }
        //eklme ekranında Rol seçimi için
        public List<Role>? Roles{ get; set; }
        public Guid RoleId{ get; set; }
    }

}
