using System;

namespace RestaurantManagementApp.Domain.Models.Users.Contracts
{
    /// <summary>
    /// Lớp đại diện cho loại hợp đồng dành cho nhân viên theo hợp đồng (contract worker).
    /// </summary>
    public class ContractWorker : Contract
    {
        public decimal ContractAmount { get; set; }
        public DateTime ContractStart { get; set; }
        public DateTime ContractEnd { get; set; }

        public bool IsActive() => System.DateTime.UtcNow >= ContractStart && System.DateTime.UtcNow <= ContractEnd;
    }
}
