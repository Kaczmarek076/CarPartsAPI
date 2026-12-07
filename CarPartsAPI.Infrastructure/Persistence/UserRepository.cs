
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    internal class UserRepository : IUserRepository
    {
        
   
        private readonly IMongoCollection<Employee> employees;


        public UserRepository(IMongoDatabase database)
        {
            employees = database.GetCollection<Employee>("Employees");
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
