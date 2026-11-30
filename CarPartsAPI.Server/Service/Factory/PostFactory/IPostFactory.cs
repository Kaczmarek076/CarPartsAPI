using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;

namespace CarPartsAPI.Server.Service.Factory.PostFactory
{
    internal interface IPostFactory
    {
        public Post CreatePost(string title, string content, DateTime dateTime, Product product);
    }
}
