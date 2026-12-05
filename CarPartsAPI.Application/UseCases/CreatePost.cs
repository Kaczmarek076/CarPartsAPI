using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.Factories;


namespace CarPartsAPI.Application.UseCases
{
    public class CreatePost
    {
        private readonly IPostRepository _repository;
        private readonly IPostFactory _factory;

        public CreatePost(IPostFactory factory, IPostRepository repository)
        {
            _repository = repository;
            _factory = factory;
        }
        public async Task Execute(DtoPost dto)
        {
            // Validation (moved here from the endpoint)
            if (!Enum.IsDefined(typeof(ProductState), dto.State))
                throw new ArgumentException("Invalid product state");

            if (dto.Price < 0)
                throw new ArgumentException("Invalid product price");

            // The factory builds the Post (and its Product) through the builders
            var post = _factory.CreatePost(
                dto.Title, dto.Title, dto.Price,
                (ProductState)dto.State, dto.Vin, dto.Brand, dto.Model, dto.Year);

            // The repository interface hides that the data goes to MongoDB
            await _repository.AddPost(post);
        }
    }
}
