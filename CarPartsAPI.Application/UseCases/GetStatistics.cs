using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.UseCases
{
    /// <summary>
    /// Use case for retrieving yearly statistics.
    /// </summary>
    public class GetStatistics
    {
        private readonly IStatisticsRepository _repository;


        /// <summary>
        /// Initializes the get-statistics use case.
        /// </summary>
        /// <param name="repository">The repository used to retrieve statistics.</param>
        public GetStatistics(IStatisticsRepository repository)
        {
            _repository = repository;
        }



        /// <summary>
        /// Retrieves the statistics for all years.
        /// </summary>
        /// <returns>
        /// A task that resolves to a list of yearly statistics, or an empty list if none exist.
        /// </returns>
        public async Task<List<YearlyStatistics>> Execute()
        {
            return await _repository.GetAll();
        }
    }
}
