using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    /// <summary>
    /// Stores and retrieves <see cref="Employee"/> documents in the MongoDB "Employees" collection.
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IMongoCollection<Employee> _employees;


        /// <summary>
        /// Initializes the repository.
        /// </summary>
        /// <param name="database">The MongoDB database that contains the "Employees" collection.</param>
        public EmployeeRepository(IMongoDatabase database)
        {
            _employees = database.GetCollection<Employee>("Employees");
        }



        /// <inheritdoc />
        public async Task CreateEmployee(Employee employee)
        {
            await _employees.InsertOneAsync(employee);
        }



        /// <inheritdoc />
        public async Task UpdateEmployee(Employee employee)
        {
            await _employees.ReplaceOneAsync(e => e.Id == employee.Id, employee);
        }



        /// <inheritdoc />
        public async Task<List<Employee>> GetEmployees()
        {
            return await _employees.Find(_ => true).ToListAsync();
        }



        /// <inheritdoc />
        public async Task<Employee?> GetEmployeeById(string id)
        {
            return await _employees.Find(e => e.Id == id).FirstOrDefaultAsync();
        }



        /// <inheritdoc />
        public async Task<bool> DeleteEmployee(string id)
        {
            var result = await _employees.DeleteOneAsync(e => e.Id == id);

            return result.DeletedCount > 0;
        }


    }
}