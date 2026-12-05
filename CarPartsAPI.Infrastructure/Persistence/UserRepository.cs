
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    internal class UserRepository : IUserRepository
    {
        
        private readonly MongoClient _mongoClient;
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<Employee> employees;


        public UserRepository()
        {
            string _connectionString = "mongodb://localhost:27017";
            _mongoClient = new MongoClient(_connectionString);
            _database = _mongoClient.GetDatabase("dbCarParts");
            employees = _database.GetCollection<Employee>("Employees");
        }

        public async Task AddEmployee(Employee employee)
        {
            await employees.InsertOneAsync(employee);
        }

        public async Task<List<Employee>> GetEmployees()
        {
            return await employees.Find(_ => true).ToListAsync();
        }
    }
}
