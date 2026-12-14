

using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.DTOs
{
    /// <summary>
    /// Represents a post and its associated product for API use.
    /// </summary>
    public class PostDTO
    {

        public string _Id { get; set; }
        public string _Title { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the post was created.
        /// </summary>
        public DateTime _DateTime { get; set; }

        /// <summary>
        /// Gets or sets the product included in the post.
        /// </summary>
        public ProductDTO _Product { get; set; }


        public PostDTO() { }

        /// <summary>
        /// Initializes a post DTO from a post domain entity.
        /// </summary>
        /// <param name="post">The post entity to convert.</param>
        public PostDTO(Post post)
        {
            _Id = post.Id;
            _Title = post.Title;
            _DateTime = post.DateTime;

            // Converts the product from the domain entity to a DTO.
            _Product = new ProductDTO(post.Product);
        }

    }
}
