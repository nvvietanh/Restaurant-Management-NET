namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents the status of a table.
    /// </summary>
    public enum TableStatus
    {
        Available,   // Available table
        Reserved,    // Reserved table
        Occupied,    // Table currently occupied
        Dirty        // Table not cleaned after use
    }
}