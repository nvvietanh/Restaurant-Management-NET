namespace RestaurantManagementApp.Domain.Models.Users.Contracts
{
    /// <summary>
    /// Lớp đại diện cho hợp đồng theo giờ.
    /// </summary>
    public class HourlyContract : Contract
    {
        public decimal HourlyRate { get; set; }
        public double HoursWorkedThisPeriod { get; set; }

        public decimal CalculatePay() => (decimal)HoursWorkedThisPeriod * HourlyRate;
    }
}
