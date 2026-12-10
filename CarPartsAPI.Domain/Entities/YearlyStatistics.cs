using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Entities
{
    public class YearlyStatistics
    {
        public int _Year { get; }
        private readonly Dictionary<Months, List<Post>> _postsByMonth = new();

        public YearlyStatistics(int year)
        {
            _Year = year;
            foreach (Months month in Enum.GetValues<Months>())
            {
                _postsByMonth[month] = new List<Post>();
            }
        }
    }
}
