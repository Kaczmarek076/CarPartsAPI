using CarPartsAPI.Application.DTOs;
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

        public async Task<List<PostDTO>> Execute()
        {
            //return await _repository.GetPosts();
            
            // Henter alle opslag fra vores repository.
            var posts = await _repository.GetPosts();

            // Konverterer opslagene fra Domain Entities til DTO'er.
            return posts.Select(post => new PostDTO(post)).ToList();
        }

    }
}
