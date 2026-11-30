using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;

namespace CarPartsAPI.Server.Service.Factory.PostFactory
{
    internal class PostFactory : IPostFactory
    {
        public Post CreatePost(string title, string content, DateTime dateTime, Product product)
        {
            //Returns the new post using the builder pattern.
            return Builder.PostBuilder.Create()
                .WithTitle(title)
                .WithContent(content)
                .WithDateTime(dateTime)
                .WithId()
                .withProduct(product)
                .Build();
        }
    }
}
