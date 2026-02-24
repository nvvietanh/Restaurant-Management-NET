using System;
using RestaurantManagementApp.Domain.Models.Users.Employees;

namespace RestaurantManagementApp.Domain.Models.Users.Contracts
{
    /// <summary>
    /// Lớp cơ sở đại diện cho loại hợp đồng hợp đồng
    /// </summary>
    public abstract class Contract : BaseModel
    {
        // Reference to the employee this contract belongs to
        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
