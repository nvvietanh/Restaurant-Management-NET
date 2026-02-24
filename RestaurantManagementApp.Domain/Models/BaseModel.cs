namespace RestaurantManagementApp.Domain.Models
{
    public abstract class BaseModel
    {
        public Guid Id { get; set; }

        #region Audit fields

        public DateTime CreatedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public Guid? ModifiedBy { get; set; }
        public bool IsDeleted { get; set; }

        #endregion
    }
}