using CarPartsAPI.Domain.Builder;
using CarPartsAPI.Domain.Entities;


namespace CarPartsAPI.Domain.Factories
{
    /// <summary>
    /// Creates <see cref="Post"/> instances, assigning a new ID, using the product name as the title,
    /// and setting the creation time to the current time.
    /// </summary>
    public class PostFactory : IPostFactory
    {
        public Post CreatePost(Product product)
        {
            return PostBuilder.Create()
                .WithId(Guid.NewGuid().ToString())
                .WithTitle(product.Name)
                .WithDateTime(DateTime.Now)
                .WithProduct(ProductBuilder.Create()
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
