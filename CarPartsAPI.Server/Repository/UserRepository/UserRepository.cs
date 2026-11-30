using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model;
using MongoDB.Driver;

namespace CarPartsAPI.Server.Repository.UserRepository
{
    internal class UserRepository : IUserRepository
    {
        /*
        private readonly MongoClient _mongoClient;
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<Post> posts;


        public PostRepository()
        {
            string _connectionString = "mongodb://localhost:27017";
            _mongoClient = new MongoClient(_connectionString);
            _database = _mongoClient.GetDatabase("dbCarParts");
            posts = _database.GetCollection<Post>("Posts");
        }

        public async Task AddPost(Post post)
        {
            await posts.InsertOneAsync(post);
        }

        public async Task<List<Post>> GetPosts()
        {
            return await posts.Find(_ => true).ToListAsync();
        }
        */
        public Task<List<Post>> GetPosts()
        {
            throw new NotImplementedException();
        }
    }
}
