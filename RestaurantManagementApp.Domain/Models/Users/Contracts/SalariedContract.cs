namespace RestaurantManagementApp.Domain.Models.Users.Contracts
{
    /// <summary>
    /// Lớp đại diện cho hợp đồng lương cố định.
    /// </summary>
    public class SalariedContract : Contract
    {
        public decimal AnnualSalary { get; set; }

        public decimal CalculatePay(int monthsInPeriod = 1) => AnnualSalary / 12 * monthsInPeriod;
    }
}
