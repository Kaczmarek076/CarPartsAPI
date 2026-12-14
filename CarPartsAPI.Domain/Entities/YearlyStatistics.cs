using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Entities
{
    /// <summary>
    /// Holds the number of posts created in each month of a single year.
    /// </summary>
    public class YearlyStatistics
    {
        public int Year { get; }

        /// <summary>
        /// The number of posts per month, with one entry per month starting with January.
        /// </summary>
        public int[] PostsPerMonth { get; }



        /// <summary>
        /// Initializes the statistics for a year.
        /// </summary>
        /// <param name="year">The year the statistics cover.</param>
        /// <param name="postsPerMonth">
        /// Existing monthly counts, for example when loading from the database.
        /// If omitted, all twelve months start at zero.
        /// </param>
        public YearlyStatistics(int year, int[]? postsPerMonth = null)
        {
            Year = year;
            PostsPerMonth = postsPerMonth ?? new int[12];
        }



        /// <summary>
        /// Counts the post in the month it was created in.
        /// </summary>
        /// <param name="post">The post to count.</param>
        /// <exception cref="ArgumentException">Thrown when the post belongs to a different year.</exception>
        public void AddPost(Post post)
        {
            if (post.DateTime.Year != Year)
                throw new ArgumentException("The post belongs to a different year");

            PostsPerMonth[post.DateTime.Month - 1]++;
        }



        /// <summary>
        /// Gets the number of posts counted for the given month.
        /// </summary>
        /// <param name="month">The month to look up.</param>
        /// <returns>The number of posts counted in that month.</returns>
        public int GetCount(Months month) => PostsPerMonth[(int)month];
    }
}