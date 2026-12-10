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

        public async Task Execute(PostDTO postDto)
        {
            int year = postDto._DateTime.Year;

            var statistics = await _repository.GetByYearAsync(year) ?? new YearlyStatistics(year);

            statistics.AddPost(new Post(postDto._Id, postDto._Title, postDto._DateTime, postDto._Product));

            await _repository.SaveAsync(statistics);
        }
    }
}