using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Infrastructure.Persistence
{
    public class EmployeeRepository : IEmployeeRepository
    {

        private readonly IMongoCollection<Employee> _employees;

        public EmployeeRepository(IMongoDatabase database)
        {
            _employees = database.GetCollection<Employee>("Employees");
        }


        public async Task CreateEmployee(Employee employee)
        {
            await _employees.InsertOneAsync(employee);
        }

        public async Task UpdateEmployee(Employee employee)
        {
            await _employees.ReplaceOneAsync(e => e._Id == employee._Id, employee);
        }
        
        //-----------------------------------------------------
        // Henter alle medarbejdere fra MongoDB.
        public async Task<List<Employee>> GetEmployees()
        {
            // Find(_ => true) betyder, at alle dokumenter
            // i Employees-collection skal hentes.
            return await _employees.Find(_ => true).ToListAsync();
        }
        
        //-----------------------------------------------------
        // Henter en bestemt medarbejder ud fra medarbejderens ID.
        public async Task<Employee?> GetEmployeeById(string id)
        {
            // Finder medarbejderen, hvor _Id matcher det
            // ID, som vi har modtaget fra vores UseCase.
            return await _employees
                .Find(e => e._Id == id)
                .FirstOrDefaultAsync();
        }

        //-----------------------------------------------------
        // Sletter en bestemt medarbejder fra MongoDB.
        public async Task<bool> DeleteEmployee(string id)
        {
            // Finder og sletter medarbejderen ud fra ID.
            var result = await _employees
                .DeleteOneAsync(e => e._Id == id);

            // Returnerer true, hvis et dokument blev slettet.
            return result.DeletedCount > 0;
        }
    }
}



