

namespace CarPartsAPI.Domain.Entities
{
    /// <summary>
    /// Represents a post advertising a product for sale.
    /// </summary>
    public class Post
    {
        public string Id { get; set; }
        public string Title { get; set; }

        /// <summary>
        /// The date and time the post was created.
        /// </summary>
        public DateTime DateTime { get; set; }

        /// <summary>
        /// The product the post is about.
        /// </summary>
        public Product Product { get; set; }



        /// <summary>
        /// Initializes a new post.
        /// </summary>
        /// <param name="id">The unique ID of the post.</param>
        /// <param name="title">The title of the post.</param>
        /// <param name="dateTime">The date and time the post was created.</param>
        /// <param name="product">The product the post is about.</param>
        public Post(string id, string title, DateTime dateTime, Product product)
        {
            Id = id;
            Title = title;
            DateTime = dateTime;
            Product = product;
        }
    }
}
