using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.Interfaces
{

    /// <summary>
    /// Defines employee access and creation operations exposed by the user repository.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Gets all employee records.
        /// </summary>
        /// <returns>A list containing all employees.</returns>
        Task<List<Employee>> GetEmployees();



        /// <summary>
        /// Adds a new employee record.
        /// </summary>
        /// <param name="employee">The employee to add.</param>
        public Task AddEmployee(Employee employee);
    }
}
