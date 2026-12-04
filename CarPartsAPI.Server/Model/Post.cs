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
        public string _Id { get; set; }

        [BsonElement("title")]
        public string _Title { get; set; }

       //[BsonElement("content")]
        //string _Content { get; set; }

        [BsonElement("dateTime")]
       public DateTime _DateTime { get; set; }

        [BsonElement("product")]
        public Product _Product { get; set; }
        
        //-------------------------------------------------------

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
