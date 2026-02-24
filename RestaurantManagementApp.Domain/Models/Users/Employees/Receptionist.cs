namespace RestaurantManagementApp.Domain.Models.Users.Employees
{
    /// <summary>
    /// Lớp đại diện cho nhân viên lễ tân
    /// </summary>
    public class Receptionist : Employee
    {
        public string? Shift { get; set; }
        public bool HandlesReservations { get; set; }
    }
}