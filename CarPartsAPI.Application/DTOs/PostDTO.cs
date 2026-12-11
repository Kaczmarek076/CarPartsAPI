

using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.DTOs
{
    public class PostDTO
    {
        public string _Id { get; set; }
        public string _Title { get; set; }
        public DateTime _DateTime { get; set; }
        public ProductDTO _Product { get; set; }

        public PostDTO() { }

        public PostDTO(Post post)
        {
            _Id = post.Id;
            _Title = post.Title;
            _DateTime = post.DateTime;
            //_Product = post.Product;
            
            // Konverterer produktet fra Domain til ProductDTO.
            _Product = new ProductDTO(post.Product);
        }

    }
}
