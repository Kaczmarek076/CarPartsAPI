using CarPartsAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.Interfaces
{
    /// <summary>
    /// Defines persistence operations for employee records.
    /// </summary>
    public interface IEmployeeRepository
    {
        /// <summary>
        /// Creates a new employee record.
        /// </summary>
        /// <param name="employee">The employee to create.</param>
        public Task CreateEmployee(Employee employee);



        /// <summary>
        /// Updates an existing employee record.
        /// </summary>
        /// <param name="employee">The employee data to persist.</param>
        public Task UpdateEmployee(Employee employee);



        /// <summary>
        /// Gets all employee records.
        /// </summary>
        /// <returns>A list containing all employees.</returns>
        Task<List<Employee>> GetEmployees();



        /// <summary>
        /// Gets an employee by its unique identifier.
        /// </summary>
        /// <param name="id">The employee identifier.</param>
        /// <returns>The matching employee, or <see langword="null"/> when not found.</returns>
        Task<Employee?> GetEmployeeById(string id);



        /// <summary>
        /// Deletes an employee by its unique identifier.
        /// </summary>
        /// <param name="id">The employee identifier.</param>
        /// <returns><see langword="true"/> when the employee was deleted; otherwise <see langword="false"/>.</returns>
        Task<bool> DeleteEmployee(string id);
    }
}
