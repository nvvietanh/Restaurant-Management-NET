using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents a customer in a restaurant management system.
    /// </summary>
    public class Customer
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Address { get; set; }
        public int LoyaltyPoints { get; set; }
        public bool IsMember { get; set; }
        public DateTime RegistrationDate { get; set; }

        public Customer()
        {
            Id = Guid.NewGuid().ToString();
            RegistrationDate = DateTime.Now;
            LoyaltyPoints = 0;
            IsMember = false;
        }

        public Customer(string name, string phoneNumber)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            PhoneNumber = phoneNumber;
            RegistrationDate = DateTime.Now;
            LoyaltyPoints = 0;
            IsMember = false;
        }

        public void AddLoyaltyPoints(int points)
        {
            if (points > 0)
                LoyaltyPoints += points;
        }

        public bool UseLoyaltyPoints(int points)
        {
            if (points <= LoyaltyPoints && points > 0)
            {
                LoyaltyPoints -= points;
                return true;
            }
            return false;
        }
    }
}