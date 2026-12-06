using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.UseCases
{
    public class GetPost
    {
        private readonly IPostRepository _repository;

        public GetPost(IPostRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Post>> Execute()
        {
            return await _repository.GetPosts();
        }

    }
}
