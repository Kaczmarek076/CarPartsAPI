using CarPartsAPI.Server.Model;
using MongoDB.Driver;

namespace CarPartsAPI.Server.Repository.PostRepository
{
    internal class PostRepository : IPostRepository
    {
        private readonly IMongoCollection<Post> _posts;

        public PostRepository(IMongoDatabase database)
        {
            _posts = database.GetCollection<Post>("Posts");
        }
        
        public async Task AddPost(Post post)
        {
            Console.WriteLine(post.ToString());
            await _posts.InsertOneAsync(post);
        }

        public async Task<List<Post>> GetPosts()
        {
            return await _posts.Find(_ => true).ToListAsync();
        }
    }
}
