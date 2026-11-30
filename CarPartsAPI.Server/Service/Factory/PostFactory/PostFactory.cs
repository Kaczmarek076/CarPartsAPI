using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;

namespace CarPartsAPI.Server.Service.Factory.PostFactory
{
    internal class PostFactory : IPostFactory
    {
        public Post CreatePost(string title, string content, DateTime dateTime, string productName, 
            decimal price, ProductState state, string vin, string brand, string model, int year)
        {
            //Returns the new post using the builder pattern.
            return Builder.PostBuilder.Create()
                .WithId()
                .WithTitle(title)
                .WithContent(content)
                .WithDateTime(dateTime)
                .withProduct(Builder.ProductBuilder.Create()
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
