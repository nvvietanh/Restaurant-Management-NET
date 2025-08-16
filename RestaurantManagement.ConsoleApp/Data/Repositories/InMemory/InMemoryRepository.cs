using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.InMemory
{
    /// <summary>
    /// In-memory implementation of the repository pattern
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    internal class InMemoryRepository<T> : IRepository<T> where T : class
    {
        protected readonly List<T> _entities;

        public InMemoryRepository()
        {
            _entities = new List<T>();
        }

        public virtual IEnumerable<T> GetAll()
        {
            return new List<T>(_entities);
        }

        public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _entities.AsQueryable().Where(predicate).ToList();
        }

        public virtual T GetById(string id)
        {
            throw new NotImplementedException("GetById is not implemented for generic in-memory repository");
        }

        public virtual void Add(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            _entities.Add(entity);
        }

        public virtual void Update(T entity)
        {
            // For in-memory, nothing to do as the entity is already updated in memory
        }

        public virtual void Delete(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            _entities.Remove(entity);
        }

        public virtual void DeleteById(string id)
        {
            // This is a simplified implementation for in-memory repository
            throw new NotImplementedException("DeleteById is not implemented for generic in-memory repository");
        }

        public virtual bool Exists(string id)
        {
            // Generic fallback: attempt to match property named "Id"
            if (id == null) return false;
            var prop = typeof(T).GetProperty("Id");
            if (prop == null) return false;
            return _entities.Any(e => prop.GetValue(e)?.ToString() == id);
        }

        public virtual bool SaveChanges()
        {
            // For in-memory repository, no need to save changes
            return true;
        }
    }
}