using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.Interfaces
{
    /// <summary>
    /// Defines persistence operations for posts.
    /// </summary>
    public interface IPostRepository
    {
        /// <summary>
        /// Adds a new post record.
        /// </summary>
        /// <param name="post">The post to add.</param>
        public Task AddPost(Post post);



        /// <summary>
        /// Gets all post records.
        /// </summary>
        /// <returns>A list containing all posts.</returns>
        Task<List<Post>> GetPosts();
    }
}
