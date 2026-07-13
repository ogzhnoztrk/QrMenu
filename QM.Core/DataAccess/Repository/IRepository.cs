using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using QM.Core.Models;

namespace QM.Core.DataAccess.Repository
{
 
        public interface IRepository<T> where T : class
        {
        T GetFirstOrDefault(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = true);
        T GetLastByOrder<TKey>(Expression<Func<T, bool>> filter, Expression<Func<T, TKey>> orderBy, bool descending = false);
        ICollection<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);
        void Add(T entity);
        void Remove(T entity);
        void Update(T entity);
    }

}
