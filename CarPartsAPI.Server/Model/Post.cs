using MongoDB.Bson.Serialization.Attributes;

namespace CarPartsAPI.Server.Model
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

        [BsonElement("content")]
        string _Content { get; set; }

        [BsonElement("dateTime")]
        DateTime _DateTime { get; set; }

        [BsonElement("product")]
        Product _Product { get; set; }

        public Post(string title, string content, DateTime dateTime, Product product)
        {
            _Id = Guid.NewGuid().ToString();
            _Title = title;
            _Content = content;
            _DateTime = dateTime;
            _Product = product;
        }

        public override string ToString()
        {
            return $"Id: {_Id}, Title: {_Title}, Content: {_Content}, DateTime: {_DateTime}, Product: {_Product.ToString}";
        }
    }
}
