using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.UseCases
{
    public class GetStatistics
    {
        public readonly IStatisticsRepository _repository;

        public GetStatistics(IStatisticsRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<YearlyStatistics>> Execute()
        {
            return await _repository.GetAllStatisticsAsync();
        }
    }
}
