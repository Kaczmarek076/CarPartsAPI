using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Entities
{
    internal class Statistics
    {
        public int _Year { get; set; }
        public Months _Month { get; set; }
        public List<Post> _AmountPosts { get; set; }

        public Statistics(int year, Months month, List<Post> amountPosts)
        {
            _Year = year;
            _Month = month;
            _AmountPosts = amountPosts;
        }
    }
}
