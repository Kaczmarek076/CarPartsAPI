using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;

namespace CarPartsAPI.Server.Service.Builder
{
    /// <summary>
    /// Fluent builder pattern to create the post, using _title, _content and _dateTime 
    /// </summary>
    internal class PostBuilder
    {
        private string _Id;
        private string _title;
        private string _content;
        private DateTime _dateTime;
        private Product _Product;


        private PostBuilder() { }

        public static PostBuilder Create()
        {
            return new PostBuilder();
        }

        public PostBuilder WithTitle(string title)
        {
            _title = title;
            return this;
        }

        public PostBuilder WithContent(string content)
        {
            _content = content;
            return this;
        }
        public PostBuilder WithDateTime(DateTime dateTime)
        {
            _dateTime = dateTime;
            return this;
        }

        public PostBuilder WithId()
        {
            _Id = new Guid().ToString();        
            return this;
        }

        public PostBuilder withProduct(Product product)
        {
            _Product = product;
            return this;
        }
        public Post Build()
        {
            return new Post(_title, _content, _dateTime, _Product);
        }
    }
}