namespace RestaurantManagementApp.Domain.Models.Users.Employees
{
    /// <summary>
    /// Lớp đại diện cho nhân viên thu ngân
    /// </summary>
    public class Cashier : Employee
    {
        public string? TerminalId { get; set; }
        public bool CanProcessRefunds { get; set; }
        public string? TillNumber { get; set; }
        public string? Shift { get; set; }
    }
}
