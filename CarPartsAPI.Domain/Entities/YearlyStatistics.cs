using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Entities
{
    public class YearlyStatistics
    {
        public int Year { get; }
        public int[] PostsPerMonth { get; }

        public YearlyStatistics(int year, int[]? postsPerMonth = null)
        {
            Year = year;
            PostsPerMonth = postsPerMonth ?? new int[12];
        }

        public void AddPost(Post post)
        {
            if (post.DateTime.Year != Year)
                throw new ArgumentException("The post belongs to a different year");

            PostsPerMonth[post.DateTime.Month - 1]++;
        }

        public int GetCount(Months month) => PostsPerMonth[(int)month];
    }
}