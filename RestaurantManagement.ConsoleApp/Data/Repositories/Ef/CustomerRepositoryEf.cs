using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Ef
{
    internal class CustomerRepositoryEf : EfRepository<Customer>, ICustomerRepository
    {
        public CustomerRepositoryEf(RestaurantDbContext db) : base(db) { }

        public Customer GetByPhone(string phoneNumber)
        {
            return _set.FirstOrDefault(c => c.PhoneNumber == phoneNumber);
        }

        public IEnumerable<Customer> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return new List<Customer>();
            var n = name.ToLower();
            return _set.Where(c => c.Name.ToLower().Contains(n)).ToList();
        }

        public bool Exists(string id)
        {
            return _set.Any(c => c.Id == id);
        }

        public bool ExistsByPhone(string phoneNumber)
        {
            return _set.Any(c => c.PhoneNumber == phoneNumber);
        }

        public void Delete(string id)
        {
            DeleteById(id);
        }
    }
}
