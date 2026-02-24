namespace RestaurantManagementApp.Domain.Models.Users.Contracts
{
    /// <summary>
    /// Lớp đại diện cho hợp đồng làm việc bán thời gian.
    /// </summary>
    public class PartTimeContract : Contract
    {
        public decimal HourlyRate { get; set; }
        public double AverageWeeklyHours { get; set; }

        public decimal EstimateWeeklyPay() => (decimal)AverageWeeklyHours * HourlyRate;
    }
}
