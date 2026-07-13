using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace QM.Models
{
    public class Category
    {
        [Key]
        public Guid CategoryId { get; set; }
        [ForeignKey(nameof(Company))]
        public Guid? CompanyId { get; set; }
        public Company? Company { get; set; }
        public string Description { get; set; }
         
        public string? PhotoPath { get; set; }
        public int? DisplayOrder { get; set; }


    }


    /// <summary>
    /// kategori olusturulken company id nin hwt içerisinden gelmesi için
    /// </summary>
    public class CategoryDto
    {
 
        public Guid CategoryId { get; set; }
         public Guid? CompanyId { get; set; }
        public Company? Company { get; set; }
        public string Description { get; set; }
         public IFormFile? photo { get; set; }
        public string? PhotoPath { get; set; }
        public int? DisplayOrder { get; set; }

    }
}
