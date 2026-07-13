using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QM.Core.DataAccess.Repository;
using QM.Core.Models;
using QM.Data.Context;

namespace QM.Data.Repository.BaseRepositories
{
    public class SqlRepositoryBase<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _dbContext;
        internal DbSet<T> _db;
        public SqlRepositoryBase(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _db = _dbContext.Set<T>();
        }

        public void Add(T entity)
        {
            try
            {
                _db.Add(entity);
                _dbContext.SaveChanges();

            }
            catch (Exception ex)
            {
                throw new Exception($"Hata: {nameof(T)} SqlRepositoryBase.Add()", ex);
            }
            finally
            {
                GC.Collect();
            }
        }

        public ICollection<T> GetAll(Expression<Func<T, bool>>? filter = null, string? includeProperties = null)
        {
            try
            {
                IQueryable<T> query = _db;
                if (filter != null)
                {
                    query = query.Where(filter);

                }
                if (includeProperties != null)
                {
                    foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        query = query.Include(includeProp);
                    }
                }

                return query.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Hata: {nameof(T)} SqlRepositoryBase.GetAll()", ex);
            }
            finally
            {
                GC.Collect();
            }
        }

        public T GetFirstOrDefault(Expression<Func<T, bool>> filter, string? includeProperties = null, bool tracked = true)
        {
            try
            {
                IQueryable<T> query;
                if (tracked)
                {
                    query = _db;

                }
                else
                {
                    query = _db.AsNoTracking();

                }

                query = query.Where(filter);
                if (includeProperties != null)
                {
                    foreach (var includeProp in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        query = query.Include(includeProp);
                    }
                }
                return query.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Hata: {nameof(T)} SqlRepositoryBase.GetFirstOrDefault()", ex);
            }
            finally
            {
                GC.Collect();
            }
        }

        public T GetLastByOrder<TKey>(Expression<Func<T, bool>> filter, Expression<Func<T, TKey>> orderBy, bool descending = false) 
        {
            IQueryable<T> query = _db.Where(filter);
            if (descending)
            {
                var data = query.OrderByDescending(orderBy);
                var x = data.FirstOrDefault();
                return x;
            }
            else
            {
                var data = query.OrderBy(orderBy);
                var x = data.LastOrDefault();
                return x;
            }
            }
        public void Remove(T entity)
        {
            try
            {
                _db.Remove(entity);
                _dbContext.SaveChanges();

            }
            catch (Exception ex)
            {
                throw new Exception($"Hata: {nameof(T)} SqlRepositoryBase.Remove()", ex);
            }
            finally
            {
                GC.Collect();
            }
        }

        public void Update(T entity)
        {
            try
            {
                _db.AttachRange(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
                _dbContext.SaveChanges();

            }
            catch (Exception ex)
            {
                throw new Exception($"Hata: {nameof(T)} SqlRepositoryBase.Update()", ex);
            }
            finally { GC.Collect(); }
        }
    }
}
