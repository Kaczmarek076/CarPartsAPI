using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;
using CarPartsAPI.Server.Model.Users;
using MongoDB.Driver;

namespace CarPartsAPI.Server.Repository.LoginRepository
{
    internal class LoginRepository : ILoginRepository
    {
        private readonly MongoClient _mongoClient;
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<EmployeeCredentials> _credentials;


        public LoginRepository()
        {
            string _connectionString = "mongodb://localhost:27017";
            _mongoClient = new MongoClient(_connectionString);
            _database = _mongoClient.GetDatabase("dbCarParts");
            _credentials = _database.GetCollection<EmployeeCredentials>("EmployeeCredentials");
        }

    
        public bool LoginSuccesfull(EmployeeCredentials credentials)
        {
            //var filter = Builders<EmployeeCredentials>.Filter.Eq("Username", credentials._Username) & Builders<EmployeeCredentials>.Filter.Eq("Password", credentials.Password);
            //var result = _credentials.Find(filter).FirstOrDefault();
            //return result != null;
            return false;
        }
    }
}
