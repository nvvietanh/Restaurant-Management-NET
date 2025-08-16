using System;

namespace RestaurantManagement.ConsoleApp.Business.Services.Contracts
{
    /// <summary>
    /// Provides reporting and aggregation utilities for the restaurant domain.
    /// Implementations should leverage LINQ and common .NET collections to compute results
    /// and StringBuilder to generate text reports.
    /// </summary>
    internal interface IStatisticsService
    {
        /// <summary>
        /// Builds a human-readable summary report for the given date range.
        /// </summary>
        /// <param name="from">Start date (inclusive)</param>
        /// <param name="to">End date (inclusive)</param>
        /// <param name="topN">Top N best-selling menu items to include</param>
        /// <returns>Report content as plain text</returns>
        string BuildSummaryReport(DateTime from, DateTime to, int topN = 5);
    }
}
