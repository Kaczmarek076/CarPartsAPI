

namespace CarPartsAPI.Domain.Entities
{
    public class Post
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public DateTime DateTime { get; set; }
        public Product Product { get; set; }

        public Post(string id, string title, DateTime dateTime, Product product)
        {
            Id = id;
            Title = title;
            DateTime = dateTime;
            Product = product;
        }
    }
}
