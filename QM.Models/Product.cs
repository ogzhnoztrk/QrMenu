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
    public class Product
    {
        [Key]
        public Guid ProductId { get; set; }

        [ForeignKey(nameof(CategorySub))]
        public Guid? SubCategoryId { get; set; }
        public SubCategory? CategorySub { get; set; }

        [ForeignKey(nameof(Category))]
        public Guid? CategoryId { get; set; }
        public Category? Category { get; set; }


        public string Name { get; set; }
        public string? Description { get; set; }
        public float? Price { get; set; }
        public float? DiscountRate { get; set; }
        public string? PhotoPath { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsFavorite { get; set; }
    }
    public class ProductDto
    {
        public Guid ProductId { get; set; }
        public Guid? SubCategoryId { get; set; }
        public Guid? CategoryId{ get; set; }
        public List<Category> Categories { get; set; }
        public List<SubCategory> SubCategories { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public float? Price { get; set; }
        public float? DiscountRate { get; set; }
        public IFormFile? photo{ get; set; }
        public string? PhotoPath { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsFavorite { get; set; }

    }


}
