using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.Interfaces
{
    public interface IPostRepository
    {
        public Task AddPost(Post post);

        Task<List<Post>> GetPosts();
    }
}
