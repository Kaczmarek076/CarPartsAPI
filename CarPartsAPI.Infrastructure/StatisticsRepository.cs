using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Infrastructure
{
    public class StatisticsRepository : IStatisticsRepository
    {

        public readonly IMongoCollection<YearlyStatistics> _statistics;

        public StatisticsRepository(IMongoDatabase database)
        {
            _statistics = database.GetCollection<YearlyStatistics>("Statistics");
        }

        public async Task CreateNewStatistic(YearlyStatistics statistics)
        {
            await _statistics.InsertOneAsync(statistics);
        }

        public async Task<List<YearlyStatistics>> GetAllStatisticsAsync()
        {
            return await _statistics.Find(_ => true).ToListAsync();
        }

        public async Task UpdateStatisticsAsync(YearlyStatistics statistics)
        {
            throw new NotImplementedException();
        }
    }
}
