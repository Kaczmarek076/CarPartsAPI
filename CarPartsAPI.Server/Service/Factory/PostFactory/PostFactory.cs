using CarPartsAPI.Server.Model;
using CarPartsAPI.Server.Model.Posts;
using CarPartsAPI.Server.Service.Builder;

namespace CarPartsAPI.Server.Service.Factory.PostFactory
{
    internal class PostFactory : IPostFactory
    {
        public Post CreatePost(string title, string productName, 
            decimal price, ProductState state, string vin, string brand, string model, int year)
        {
            //Returns the new post using the builder pattern.
            return PostBuilder.Create()
                .WithId()
                .WithTitle(title)
                //.WithContent(content)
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
