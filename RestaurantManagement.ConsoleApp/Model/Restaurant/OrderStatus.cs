namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents the status of an order.
    /// </summary>
    public enum OrderStatus
    {
        Pending,    // no action has been taken yet.
        InKitchen,  // marks the point when an order has entered the kitchen and is in the process of being prepared; have not yet begun active preparation.
        Preparing,  // chef is actively working on the order.
        Ready,      // ready to be served by the waiter.
        Served,     // served to the customer.
        Completed,  // preparation, serving, and any post-service tasks—have been finished.
        Cancelled   // 
    }
}