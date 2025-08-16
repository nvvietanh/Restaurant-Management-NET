using RestaurantManagement.ConsoleApp.Model;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Contracts
{
    // Read-only operations
    internal interface IReadRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T GetById(string id);
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
    }

    // Write operations
    internal interface IWriteRepository<T> where T : class
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void DeleteById(string id);
    }

    // Existence check
    internal interface IExistRepository<T> where T : class
    {
        bool Exists(string id);
    }

    // Aggregate interface (optional usage)
    internal interface IRepository<T> : IReadRepository<T>, IWriteRepository<T>, IExistRepository<T> where T : class
    {
        bool SaveChanges();
    }
}