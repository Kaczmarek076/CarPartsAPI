using CarPartsAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        public Task CreateEmployee(Employee employee);
        public Task UpdateEmployee(Employee employee);
        
        //--------------------------------------
        // Kontrakt for hentning af alle medarbejdere.
        Task<List<Employee>> GetEmployees();
        
        
        //---------------- nyt her under ----------------------
        // Kontrakt for hentning af en bestemt
        // medarbejder ud fra medarbejderens ID.
        Task<Employee?> GetEmployeeById(string id);

        //--------------------------------------
        // Kontrakt for sletning af en medarbejder
        // ud fra medarbejderens ID.
        Task<bool> DeleteEmployee(string id);
    }
}
