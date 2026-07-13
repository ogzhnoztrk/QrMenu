using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QM.Models
{
    public class RoleDetail
    {
        public RoleDetail(Guid _roleId, Guid _userId)
        {
            RoleId = _roleId;
            UserId = _userId;               
        }

        public RoleDetail()
        {
            
        }

        [Key]    
        public Guid RoleDetailId { get; set; }

        [ForeignKey(nameof(Role))]
        public Guid RoleId { get; set; }
        public Role Role { get; set; }

        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }
        public User User { get; set; }
    }




}
