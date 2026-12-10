using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.UseCases
{
    public class UpdateStatistics
    {
        private readonly IStatisticsRepository _repository;

        public UpdateStatistics(IStatisticsRepository repository)
        {
            _repository = repository;
        }

        public async Task Execute(Post post)
        {
            int year = post.DateTime.Year;

            var statistics = await _repository.GetByYearAsync(year) ?? new YearlyStatistics(year);

            statistics.AddPost(post);

            await _repository.SaveAsync(statistics);
        }
    }
}