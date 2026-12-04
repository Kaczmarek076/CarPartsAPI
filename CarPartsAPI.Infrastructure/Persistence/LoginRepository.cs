using CarPartsAPI.Server.Model.User;
using CarPartsAPI.Server.Model.Users;
using MongoDB.Driver;

namespace CarPartsAPI.Server.Repository.LoginRepository
{
    internal class LoginRepository : ILoginRepository
    {
        private readonly MongoClient _mongoClient;
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<Employee> employees;


        public LoginRepository()
        {
            string _connectionString = "mongodb://localhost:27017";
            _mongoClient = new MongoClient(_connectionString);
            _database = _mongoClient.GetDatabase("dbCarParts");
            employees = _database.GetCollection<Employee>("Employees");
        }


        public async Task<Employee?> LoginSuccesfull(EmployeeCredentials credentials)
        {
            var filter = Builders<Employee>.Filter.Eq("Credentials.Username", credentials._Username) & Builders<Employee>.Filter.Eq("Credentials.Password", credentials._Password);
            var result = await employees.Find(filter).FirstOrDefaultAsync();
            return result;
        }
    }
}
