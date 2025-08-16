using System;

namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents a table.
    /// </summary>
    public class Table
    {
        public string Id { get; set; }
        public int Number { get; set; }
        public int Capacity { get; set; }
        public TableStatus Status { get; set; }
        public string Location { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastStatusChange { get; set; }

        public Table()
        {
            Id = Guid.NewGuid().ToString();
            IsActive = true;
            Status = TableStatus.Available;
            LastStatusChange = DateTime.Now;
        }

        public Table(int number, int capacity, string location)
        {
            Id = Guid.NewGuid().ToString();
            Number = number;
            Capacity = capacity;
            Location = location;
            Status = TableStatus.Available;
            IsActive = true;
            LastStatusChange = DateTime.Now;
        }

        public void ChangeStatus(TableStatus newStatus)
        {
            Status = newStatus;
            LastStatusChange = DateTime.Now;
        }
    }
}