using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QM.Models
{
    public class Company
    {
        [Key]
        public Guid CompanyId { get; set; }
        public string Name { get; set; }
        public string Address{ get; set; }
        public string Phone { get; set; }
        public DateTime ActivateDate { get; set; }
    }

}
