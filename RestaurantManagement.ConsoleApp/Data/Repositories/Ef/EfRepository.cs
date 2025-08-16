using Microsoft.EntityFrameworkCore;
using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Ef
{
    internal class EfRepository<T> : IRepository<T> where T : class
    {
        protected readonly RestaurantDbContext _db;
        protected readonly DbSet<T> _set;

        public EfRepository(RestaurantDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _set = _db.Set<T>();
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _set.AsNoTracking().ToList();
        }

        public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _set.AsNoTracking().Where(predicate).ToList();
        }

        public virtual T GetById(string id)
        {
            // Default implementation assumes property "Id"
            var param = Expression.Parameter(typeof(T), "e");
            var prop = Expression.PropertyOrField(param, "Id");
            var idConst = Expression.Constant(id);
            var equal = Expression.Equal(prop, idConst);
            var lambda = Expression.Lambda<Func<T, bool>>(equal, param);
            return _set.FirstOrDefault(lambda);
        }

        public virtual bool Exists(string id)
        {
            if (id == null) return false;
            var param = Expression.Parameter(typeof(T), "e");
            var prop = Expression.PropertyOrField(param, "Id");
            var idConst = Expression.Constant(id);
            var equal = Expression.Equal(prop, idConst);
            var lambda = Expression.Lambda<Func<T, bool>>(equal, param);
            return _set.AsNoTracking().Any(lambda);
        }

        public virtual void Add(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _set.Add(entity);
            _db.SaveChanges();
        }

        public virtual void Update(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _set.Update(entity);
            _db.SaveChanges();
        }

        public virtual void Delete(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _set.Remove(entity);
            _db.SaveChanges();
        }

        public virtual void DeleteById(string id)
        {
            var entity = GetById(id);
            if (entity != null)
            {
                Delete(entity);
            }
        }

        public virtual bool SaveChanges()
        {
            return _db.SaveChanges() > 0;
        }
    }
}
