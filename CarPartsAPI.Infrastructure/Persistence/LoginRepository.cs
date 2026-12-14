 
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.ValueObjects;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    /// <summary>
    /// Looks up employees by their login credentials in the MongoDB "Employees" collection.
    /// </summary>
    internal class LoginRepository : ILoginRepository
    {
        private readonly IMongoCollection<Employee> employees;


        /// <summary>
        /// Initializes the repository.
        /// </summary>
        /// <param name="database">The MongoDB database that contains the "Employees" collection.</param>
        public LoginRepository(IMongoDatabase database)
        {
            employees = database.GetCollection<Employee>("Employees");
        }



        /// <inheritdoc />
        public async Task<Employee?> LoginSuccesfull(EmployeeCredentials credentials)
        {
            var filter = Builders<Employee>.Filter.Eq(e => e.Credentials.Username, credentials.Username) 
                & Builders<Employee>.Filter.Eq(e => e.Credentials.Password, credentials.Password);

            var result = await employees.Find(filter).FirstOrDefaultAsync();
            return result;
        }
    }
}
