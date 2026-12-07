

using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.DTOs
{
    public class PostDTO
    {
        public string _Id { get; set; }
        public string _Title { get; set; }
        public DateTime _DateTime { get; set; }
        public Product _Product { get; set; }

        public PostDTO() { }

        public PostDTO(Post post)
        {
            _Id = post._Id;
            _Title = post._Title;
            _DateTime = post._DateTime;
            _Product = post._Product;
        }

    }
}
