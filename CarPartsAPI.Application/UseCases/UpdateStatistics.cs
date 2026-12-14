using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.UseCases
{
    /// <summary>
    /// Use case for updating yearly statistics when a post is created.
    /// </summary>
    public class UpdateStatistics
    {
        private readonly IStatisticsRepository _repository;


        /// <summary>
        /// Initializes the update-statistics use case.
        /// </summary>
        /// <param name="repository">The repository used to load and save yearly statistics.</param>
        public UpdateStatistics(IStatisticsRepository repository)
        {
            _repository = repository;
        }




        /// <summary>
        /// Adds the post to the statistics for the year it was created in,
        /// creating the statistics for that year if none exist yet.
        /// </summary>
        /// <param name="post">The post to include in the statistics.</param>
        /// <returns>A task that completes once the updated statistics are saved.</returns>
        public async Task Execute(Post post)
        {
            int year = post.DateTime.Year;
            var statistics = await _repository.GetByYearAsync(year) ?? new YearlyStatistics(year);

            statistics.AddPost(post);
            await _repository.SaveAsync(statistics);
        }
    }
}