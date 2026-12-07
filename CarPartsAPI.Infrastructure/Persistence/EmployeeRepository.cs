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
    }
}



