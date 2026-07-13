using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QM.Models
{
    public class CompanyTheme
    {
        [Key]
        public Guid CompanyThemeId { get; set; }

        public string SubDomainName { get; set; }


        [ForeignKey(nameof(Theme))]
        public Guid ThemeId { get; set; }
        public Theme? Theme { get; set; }

        [ForeignKey(nameof(Company))]
        public Guid CompanyId { get; set; }
        public Company? Company { get; set; }


    }
    public class CompanyThemeDto
    {
        public Guid CompanyThemeId { get; set; }
        public string SubDomainName { get; set; }

        public Guid ThemeId { get; set; }
        public Theme? Theme { get; set; }

        public Guid CompanyId { get; set; }
        public Company? Company { get; set; }


    }
    public class CompanyThemeAddDto
    {
        public Guid CompanyThemeId { get; set; }
        public string SubDomainName { get; set; }

        public Guid ThemeId { get; set; }
        public List<Theme> Themes{ get; set; }

        public Guid CompanyId { get; set; }
        public List<Company> Companies{ get; set; }


    }





}
