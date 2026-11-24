using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Server.Model
{
    /// <summary>
    /// Post model class to define the post 
    /// </summary>
    internal class Post
    {
        string _Title { get; set; }
        string _Content { get; set; }
        DateTime _DateTime { get; set; }

        public Post(string title, string content, DateTime dateTime)
        {
            Console.WriteLine("Creating a new post... in model");
            _Title = title;
            _Content = content;
            _DateTime = dateTime;
        }

        public override string ToString()
        {
            return $"Title: {_Title}, Content: {_Content}, DateTime: {_DateTime}";
        }
    }
}
