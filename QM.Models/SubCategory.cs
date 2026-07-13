using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace QM.Models
{
    public class SubCategory
    {
        [Key]
        public Guid SubCategoryId { get; set; }
        [ForeignKey(nameof(Category))]
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }
        public string Description { get; set; }
        public string? PhotoPath { get; set; }
        public int? DisplayOrder { get; set; }
    }
    public class SubCategoryDto 
    {       
        public Guid SubCategoryId { get; set; }
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }
        public string Description { get; set; }
        public IFormFile? photo { get; set; }
        public string? PhotoPath { get; set; }
        public int? DisplayOrder { get; set; }

    }

}
