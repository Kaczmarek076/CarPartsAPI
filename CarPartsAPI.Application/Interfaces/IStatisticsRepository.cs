using CarPartsAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.Interfaces
{
    /// <summary>
    /// Defines persistence operations for yearly statistics.
    /// </summary>
    public interface IStatisticsRepository
    {
        /// <summary>
        /// Gets the yearly statistics for a specific year.
        /// </summary>
        /// <param name="year">The year to retrieve.</param>
        /// <returns>The matching statistics, or <see langword="null"/> when none are found.</returns>
        Task<YearlyStatistics?> GetByYearAsync(int year);



        /// <summary>
        /// Saves yearly statistics.
        /// </summary>
        /// <param name="statistics">The statistics record to save.</param>
        Task SaveAsync(YearlyStatistics statistics);



        /// <summary>
        /// Gets all yearly statistics records.
        /// </summary>
        /// <returns>A list containing the statistics records.</returns>
        Task<List<YearlyStatistics>> GetAll();

    }
}
