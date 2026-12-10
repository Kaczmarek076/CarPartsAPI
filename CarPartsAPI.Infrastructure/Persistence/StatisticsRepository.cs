using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    internal class StatisticsRepository : IStatisticsRepository
    {
        private readonly IMongoCollection<YearlyStatistics> _statistics;

        public StatisticsRepository(IMongoDatabase database)
        {
            _statistics = database.GetCollection<YearlyStatistics>("Statistics");
        }

        public async Task<YearlyStatistics?> GetByYearAsync(int year)
        {
            return await _statistics.Find(s => s._Year == year).FirstOrDefaultAsync();
        }

        public async Task SaveAsync(YearlyStatistics statistics)
        {
            await _statistics.ReplaceOneAsync(
                s => s._Year == statistics._Year,
                statistics,
                new ReplaceOptions { IsUpsert = true });
        }

        public async Task<List<YearlyStatistics>> GetAll()
        {
            return await _statistics.Find(_ => true).ToListAsync();
        }
    }
}