using MongoDB.Bson.Serialization.Attributes;

namespace CarPartsAPI.Server.Model.Users
{
    internal class EmployeeCredentials
    {
        [BsonElement("Username")]
        public string _Username { get; set; }
        [BsonElement("Password")]
        public string _Password { get; set; }
     
        public EmployeeCredentials(string username, string password)
        {
            _Username = username;
            _Password = password;
        }


    }
}
