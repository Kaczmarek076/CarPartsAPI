

namespace CarPartsAPI.Domain.Entities
{
    public class Post
    {
        public string _Id { get; set; }
        public string _Title { get; set; }
        public DateTime _DateTime { get; set; }
        public Product _Product { get; set; }

        public Post(string id, string title, DateTime dateTime, Product product)
        {
            _Id = id;
            _Title = title;
            _DateTime = dateTime;
            _Product = product;
        }
    }
}
