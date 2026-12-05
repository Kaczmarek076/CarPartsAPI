using CarPartsAPI.Domain.Builder;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;


namespace CarPartsAPI.Domain.Factories
{
    public class PostFactory : IPostFactory
    {
        public Post CreatePost(string title, string productName, 
            decimal price, ProductState state, string vin, string brand, string model, int year)
        {
            //Returns the new post using the builder pattern.
            return PostBuilder.Create()
                .WithId()
                .WithTitle(title)
                .WithDateTime()
                .withProduct(ProductBuilder.Create()
                    .WithName(productName)
                    .WithPrice(price)
                    .WithState(state)
                    .WithVin(vin)
                    .WithBrand(brand)
                    .WithModel(model)
                    .WithYear(year)
                    .Build())
                .Build();
        }
    }
}
