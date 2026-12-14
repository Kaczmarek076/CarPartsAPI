using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;


namespace CarPartsAPI.Application.UseCases
{
    /// <summary>
    /// Use case for retrieving all posts.
    /// </summary>
    public class GetPost
    {
        private readonly IPostRepository _repository;

        /// <summary>
        /// Initializes the get-posts use case.
        /// </summary>
        /// <param name="repository">The repository used to retrieve posts.</param>
        public GetPost(IPostRepository repository)
        {
            _repository = repository;
        }



        /// <summary>
        /// Retrieves all posts and maps each one to a DTO.
        /// </summary>
        /// <returns>
        /// A task that resolves to a list of post DTOs, or an empty list if there are no posts.
        /// </returns>
        public async Task<List<PostDTO>> Execute()
        {
            var posts = await _repository.GetPosts();
            return posts.Select(post => new PostDTO(post)).ToList();
        }
    }
}
