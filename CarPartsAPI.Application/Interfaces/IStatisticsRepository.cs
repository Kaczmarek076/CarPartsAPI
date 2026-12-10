using CarPartsAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.Interfaces
{
    public interface IStatisticsRepository
    {
        Task<YearlyStatistics?> GetByYearAsync(int year);
        Task SaveAsync(YearlyStatistics statistics);
        Task<List<YearlyStatistics>> GetAll();

    }
}
