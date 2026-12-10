using CarPartsAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.Interfaces
{
    public interface IStatisticsRepository
    {
        //update()
        public Task UpdateStatisticsAsync(YearlyStatistics statistics);

        //getAll()
        public Task<List<YearlyStatistics>> GetAllStatisticsAsync();

        public Task CreateNewStatistic(YearlyStatistics statistics);
    }
}
