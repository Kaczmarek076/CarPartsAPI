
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
            Console.WriteLine(credentials._Username);
            var filter = Builders<Employee>.Filter.Eq("_Username", credentials._Username) & Builders<Employee>.Filter.Eq("_Password", credentials._Password);
            var result = await employees.Find(filter).FirstOrDefaultAsync();
            Console.WriteLine(result.ToString());
            return result;
        }
    }
}
