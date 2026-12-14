using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    /// <summary>
    /// Stores and retrieves <see cref="Post"/> documents in the MongoDB "Posts" collection.
    /// </summary>
    public class PostRepository : IPostRepository
    {
        private readonly IMongoCollection<Post> _posts;


        /// <summary>
        /// Initializes the repository.
        /// </summary>
        /// <param name="database">The MongoDB database that contains the "Posts" collection.</param>
        public PostRepository(IMongoDatabase database)
        {
            _posts = database.GetCollection<Post>("Posts");
        }



        /// <inheritdoc />
        public async Task AddPost(Post post)
        {
            await _posts.InsertOneAsync(post);
        }



        /// <inheritdoc />
        public async Task<List<Post>> GetPosts()
        {
            return await _posts.Find(_ => true).ToListAsync();
        }
    }
}