using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    /// <summary>
    /// Stores and retrieves <see cref="Employee"/> documents in the MongoDB "Employees" collection.
    /// </summary>
    internal class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<Employee> _employees;


        /// <summary>
        /// Initializes the repository.
        /// </summary>
        /// <param name="database">The MongoDB database that contains the "Employees" collection.</param>
        public UserRepository(IMongoDatabase database)
        {
            _employees = database.GetCollection<Employee>("Employees");
        }



        /// <inheritdoc />
        public async Task AddEmployee(Employee employee)
        {
            await _employees.InsertOneAsync(employee);
        }



        /// <inheritdoc />
        public async Task<List<Employee>> GetEmployees()
        {
            return await _employees.Find(_ => true).ToListAsync();
        }
    }
}