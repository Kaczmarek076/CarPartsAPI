using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.UseCases
{
    public class UpdateStatistics
    {
        private readonly IStatisticsRepository _repository;

        public UpdateStatistics(IStatisticsRepository repository)
        {
            _repository = repository;
        }

        public async void AddPost(PostDTO post)
        {
            int year = post._DateTime.Year;
            List<YearlyStatistics> existingStats = await _repository.GetAllStatisticsAsync();
            YearlyStatistics? statsForYear = existingStats.FirstOrDefault(s => s._Year == year);

            if (statsForYear is null)
            {
                await CreateNewStaticsAsync(post._DateTime.Year;);
                await AddPostAsync(post, postDate);
                return;
            }

            Months month = (Months)post._DateTime.Month; 
            statsForYear.AddPost(post);
            await _repository.UpdateStatisticsAsync(statsForYear);

        }

        public async Task CreateNewStaticsAsync(int year)
        {
            var newStats = new YearlyStatistics(year);
            await _repository.CreateNewStatistic(newStats);
        }
    }
}
