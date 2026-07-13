using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QM.Models;

namespace QM.Data.Context
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        //protected override void OnModelCreating(ModelBuilder modelBuilder) 
        //{ 
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<User>()
        //        .Property(x => x.UserId)
        //        .HasDefaultValue("NEWID()");
        //}



        public DbSet<User> Users{ get; set; }
        public DbSet<Role> Roles{ get; set; }
        public DbSet<RoleDetail> RoleDetails{ get; set; }


        public DbSet<Company> Companies{ get; set; }
        public DbSet<Category> Categories{ get; set; }
        public DbSet<SubCategory> SubCategories{ get; set; }
        public DbSet<Product> Products{ get; set; }        
        
        public DbSet<Theme> Themes{ get; set; }        
        public DbSet<CompanyTheme> CompanyThemes{ get; set; }        
        public DbSet<CompanyProfile> CompanyProfile { get; set; }        
    }
}
