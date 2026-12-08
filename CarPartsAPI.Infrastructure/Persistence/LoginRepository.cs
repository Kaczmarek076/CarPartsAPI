
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.ValueObjects;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure.Persistence
{
    internal class LoginRepository : ILoginRepository
    {
        private readonly IMongoCollection<Employee> employees;


        public LoginRepository(IMongoDatabase database)
        {
            employees = database.GetCollection<Employee>("Employees");
        }


        public async Task<Employee?> LoginSuccesfull(EmployeeCredentials credentials)
        {
            var filter = Builders<Employee>.Filter.Eq(e => e._Credentials._Username, credentials._Username) 
                & Builders<Employee>.Filter.Eq(e => e._Credentials._Password, credentials._Password);

            var result = await employees.Find(filter).FirstOrDefaultAsync();
            Console.WriteLine(result?.ToString() ?? "Employee not found");
            return result;
        }
    }
}
