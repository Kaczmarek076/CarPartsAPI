using MongoDB.Bson.Serialization.Attributes;
using CarPartsAPI.Server.Model.Posts;

namespace CarPartsAPI.Server.Model.Posts
{
    /// <summary>
    /// Post model class to define the post 
    /// </summary>
    internal class Post
    {
        [BsonId]
        [BsonElement("_id")]
        string _Id { get; set; }

        [BsonElement("title")]
        string _Title { get; set; }

       //[BsonElement("content")]
        //string _Content { get; set; }

        [BsonElement("dateTime")]
        DateTime _DateTime { get; set; }

        [BsonElement("product")]
        Product _Product { get; set; }

        public Post(string title, Product product)
        {
            _Id = Guid.NewGuid().ToString();
            _Title = title;
            _DateTime = DateTime.Now;
            _Product = product;
        }

        public override string ToString()
        {
            return $"Id: {_Id}, Title: {_Title}, DateTime: {_DateTime}, Product: {_Product}";
        }
    }
}
