namespace RestaurantManagementApp.Domain.Models.Users.Employees
{
    /// <summary>
    /// Lớp đại diện cho nhân viên bếp
    /// </summary>
    public class Chef : Employee
    {
        public string? Specialty { get; set; }
        public int YearsOfExperience { get; set; }
        public string? Certifications { get; set; }
        public bool IsHeadChef { get; set; } 
        public string? Station { get; set; }
    }
}
