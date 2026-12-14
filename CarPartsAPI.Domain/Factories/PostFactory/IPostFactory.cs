using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Factories
{
    /// <summary>
    /// Creates new <see cref="Post"/> instances.
    /// </summary>
    public interface IPostFactory
    {
        /// <summary>
        /// Creates a new post for the given product.
        /// </summary>
        /// <param name="product">The product the post is about.</param>
        /// <returns>A new <see cref="Post"/> for the product.</returns>
        Post CreatePost(Product product);
    }
}