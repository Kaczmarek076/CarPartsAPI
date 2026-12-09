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
                .WithTitle(product._Name)
                .WithDateTime(DateTime.Now.AddHours(1)) // skal manuelt skiftes ved sommer/vinter tid
                .withProduct(ProductBuilder.Create()
                    .WithName(product._Name)
                    .WithPrice(product._Price)
                    .WithState(product._ProductState)
                    .WithVin(product._VinNumber)
                    .WithBrand(product._Brand)
                    .WithModel(product._Model)
                    .WithYear(product._Year)
                    .Build())
                .Build();
        }
    }
}
