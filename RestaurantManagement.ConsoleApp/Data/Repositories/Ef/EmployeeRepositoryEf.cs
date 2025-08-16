using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Ef
{
    internal class EmployeeRepositoryEf : EfRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepositoryEf(RestaurantDbContext db) : base(db) { }

        public IEnumerable<Employee> GetEmployeesByType(Type employeeType)
        {
            if (employeeType == null) throw new ArgumentNullException(nameof(employeeType));
            // Use OfType for derived types; if exact type matching desired, compare GetType.
            return _set.AsNoTracking().Where(e => e.GetType() == employeeType).ToList();
        }

        public IEnumerable<Employee> SearchEmployeesByName(string searchName)
        {
            if (string.IsNullOrWhiteSpace(searchName)) return new List<Employee>();
            var n = searchName.ToLower();
            return _set.AsNoTracking().Where(e => 
                (e.FirstName != null && EF.Functions.Like(e.FirstName.ToLower(), $"%{n}%")) ||
                (e.LastName != null && EF.Functions.Like(e.LastName.ToLower(), $"%{n}%")) ||
                (e.FirstName + " " + e.LastName).ToLower().Contains(n)
            ).ToList();
        }

        public int GetEmployeeCount()
        {
            return _set.Count();
        }
    }
}
