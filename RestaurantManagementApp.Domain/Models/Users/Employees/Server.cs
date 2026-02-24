namespace RestaurantManagementApp.Domain.Models.Users.Employees
{
    /// <summary>
    /// Lớp đại diện cho nhân viên phục vụ
    /// </summary>
    public class Server : Employee
    {
        public int TableSection { get; set; }
        public int MaxTables { get; set; }
        public bool IsTrainer { get; set; }
        public string? Languages { get; set; }
    }
}
