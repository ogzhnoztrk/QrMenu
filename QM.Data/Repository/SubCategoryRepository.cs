using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using QM.Data.Context;
using QM.Data.Repository.BaseRepositories;
using QM.Data.Repository.IRepository;
using QM.Models;

namespace QM.Data.Repository
{
    public class SubCategoryRepository: SqlRepositoryBase<SubCategory>, ISubCategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public SubCategoryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

    }
}
