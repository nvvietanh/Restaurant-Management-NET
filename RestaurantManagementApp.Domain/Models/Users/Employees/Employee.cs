using System.Collections.Generic;
using RestaurantManagementApp.Domain.Models.Users.Contracts;
using RestaurantManagementApp.Domain.Models.Users.Rbac;

namespace RestaurantManagementApp.Domain.Models.Users.Employees
{
    /// <summary>
    /// Lớp đại diện cho nhân viên trong hệ thống.
    /// </summary>
    public class Employee : BaseModel
    {
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; } = null;
        public string? LastName { get; set; }
        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;

        // Một employee có thể có nhiều hợp đồng tại một thời điểm
        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();

        // Link to authentication account (optional) - FK is on Employee.UserAccountId
        public Guid? UserAccountId { get; set; }
        public Authentication.UserAccount? UserAccount { get; set; }

    }
}
