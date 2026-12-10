using CarPartsAPI.Domain.Builder;
using CarPartsAPI.Domain.Entities;


namespace CarPartsAPI.Domain.Factories
{
    public class PostFactory : IPostFactory
    {
        public Post CreatePost(Product product)
        {
            return PostBuilder.Create()
                .WithId(Guid.NewGuid().ToString())
                .WithTitle(product.Name)
                .WithDateTime(DateTime.Now)
                .withProduct(ProductBuilder.Create()
                    .WithName(product.Name)
                    .WithPrice(product.Price)
                    .WithState(product.ProductState)
                    .WithVin(product.VinNumber)
                    .WithBrand(product.Brand)
                    .WithModel(product.Model)
                    .WithYear(product.Year)
                    .Build())
                .Build();
        }
    }
}
