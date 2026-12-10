using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Entities
{
    public class YearlyStatistics
    {
        public int _Year { get; }
        public int[] _PostsPerMonth { get; }

        public YearlyStatistics(int year, int[]? postsPerMonth = null)
        {
            _Year = year;
            _PostsPerMonth = postsPerMonth ?? new int[12];
        }

        public void AddPost(Post post)
        {
            if (post._DateTime.Year != _Year)
                throw new ArgumentException("The post belongs to a different year");

            _PostsPerMonth[post._DateTime.Month - 1]++;
        }

        public int GetCount(Months month) => _PostsPerMonth[(int)month];
    }
}