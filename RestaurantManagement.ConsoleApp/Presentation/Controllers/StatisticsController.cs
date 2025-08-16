using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Controller responsible for displaying statistics and reports.
    /// </summary>
    internal class StatisticsController
    {
        private readonly IStatisticsService _statisticsService;
        private readonly IConsoleOutputHandler _outputHandler;

        public StatisticsController(IStatisticsService statisticsService, IConsoleOutputHandler outputHandler)
        {
            _statisticsService = statisticsService ?? throw new ArgumentNullException(nameof(statisticsService));
            _outputHandler = outputHandler ?? throw new ArgumentNullException(nameof(outputHandler));
        }

        public void Run()
        {
            // For demo purposes, show report for the last 7 days
            var from = DateTime.Today.AddDays(-7);
            var to = DateTime.Today;

            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("Statistics and Reports");

            var report = _statisticsService.BuildSummaryReport(from, to, topN: 5);
            System.Console.WriteLine(report);
            System.Console.WriteLine("Press any key to continue...");
            System.Console.ReadKey();
        }
    }
}
