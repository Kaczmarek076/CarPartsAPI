using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    public class PostRepository : IPostRepository
    {
        private readonly IMongoCollection<Post> _posts;

        public PostRepository(IMongoDatabase database)
        {
            _posts = database.GetCollection<Post>("Posts");
        }

        public async Task AddPost(Post post)
        {
            await _posts.InsertOneAsync(post);
        }

        public async Task<List<Post>> GetPosts()
        {
            return await _posts.Find(_ => true).ToListAsync();
        }
    }
}
