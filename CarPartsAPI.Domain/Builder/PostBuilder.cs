using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Domain.Builder
{
    /// <summary>
    /// Builds <see cref="Post"/> instances using a fluent interface.
    /// </summary>
    internal class PostBuilder
    {
        private string _Id;
        private string _title;
        private DateTime _dateTime;
        private Product _Product;

        private PostBuilder() { }


        /// <summary>
        /// Creates a new, empty post builder.
        /// </summary>
        /// <returns>A new <see cref="PostBuilder"/>.</returns>
        public static PostBuilder Create()
        {
            return new PostBuilder();
        }



        /// <summary>
        /// Sets the post title.
        /// </summary>
        /// <param name="title">The title of the post.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public PostBuilder WithTitle(string title)
        {
            _title = title;
            return this;
        }



        /// <summary>
        /// Sets the date and time of the post.
        /// </summary>
        /// <param name="date">The date and time the post was created.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public PostBuilder WithDateTime(DateTime date)
        {
            _dateTime = date;
            return this;
        }



        /// <summary>
        /// Sets the post ID.
        /// </summary>
        /// <param name="id">The unique ID of the post.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public PostBuilder WithId(string id)
        {
            _Id = id;
            return this;
        }



        /// <summary>
        /// Sets the product the post is about.
        /// </summary>
        /// <param name="product">The product included in the post.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public PostBuilder WithProduct(Product product)
        {
            _Product = product;
            return this;
        }



        /// <summary>
        /// Creates a <see cref="Post"/> from the values set so far.
        /// </summary>
        /// <returns>A new <see cref="Post"/>.</returns>
        public Post Build()
        {
            return new Post(_Id, _title, _dateTime, _Product);
        }
    }
}