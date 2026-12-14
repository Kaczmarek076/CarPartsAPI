using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    /// <summary>
    /// Stores and retrieves <see cref="YearlyStatistics"/> documents in the MongoDB "Statistics" collection,
    /// one document per year.
    /// </summary>
    internal class StatisticsRepository : IStatisticsRepository
    {
        private readonly IMongoCollection<YearlyStatistics> _statistics;


        /// <summary>
        /// Initializes the repository.
        /// </summary>
        /// <param name="database">The MongoDB database that contains the "Statistics" collection.</param>
        public StatisticsRepository(IMongoDatabase database)
        {
            _statistics = database.GetCollection<YearlyStatistics>("Statistics");
        }



        /// <inheritdoc />
        public async Task<YearlyStatistics?> GetByYearAsync(int year)
        {
            return await _statistics.Find(s => s.Year == year).FirstOrDefaultAsync();
        }



        /// <inheritdoc />
        public async Task SaveAsync(YearlyStatistics statistics)
        {
            await _statistics.ReplaceOneAsync(
                s => s.Year == statistics.Year,
                statistics,
                new ReplaceOptions { IsUpsert = true });
        }



        /// <inheritdoc />
        public async Task<List<YearlyStatistics>> GetAll()
        {
            return await _statistics.Find(_ => true).ToListAsync();
        }
    }
}