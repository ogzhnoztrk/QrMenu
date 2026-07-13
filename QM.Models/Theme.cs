using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QM.Models
{
    public class Theme
    {
        [Key]
        public Guid ThemeId { get; set; }
        public string Name { get; set; }
    }
}
