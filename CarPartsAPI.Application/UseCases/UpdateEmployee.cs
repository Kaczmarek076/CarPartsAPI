using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Application.UseCases
{
    /// <summary>
    /// Use case for updating an existing employee.
    /// </summary>
    public class UpdateEmployee
    {
        private readonly IEmployeeRepository _repository;


        /// <summary>
        /// Initializes the update-employee use case.
        /// </summary>
        /// <param name="repository">The repository used to retrieve and save employees.</param>
        public UpdateEmployee(IEmployeeRepository repository)
        {
            _repository = repository;
        }



        /// <summary>
        /// Validates the update data and applies it to the employee with the given ID.
        /// The existing password is kept unless a new one is provided.
        /// </summary>
        /// <param name="id">The ID of the employee to update.</param>
        /// <param name="employeeDto">The new employee data.</param>
        /// <returns>
        /// A task that resolves to <c>true</c> if the employee was updated,
        /// or <c>false</c> if no employee with that ID was found.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown when the ID, name, username, or address is missing, or the role is invalid.
        /// </exception>
        public async Task<bool> Execute(string id, UpdateEmployeeDTO employeeDto)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Employee ID is required");
            if (string.IsNullOrWhiteSpace(employeeDto._Name)) throw new ArgumentException("Name is required");
            if (string.IsNullOrWhiteSpace(employeeDto._Username)) throw new ArgumentException("Username is required");
            if (!Enum.IsDefined(employeeDto._Role)) throw new ArgumentException("Invalid employee role");
            if (employeeDto._Address == null) throw new ArgumentException("Address is required");

            var employee = await _repository.GetEmployeeById(id);

            if (employee == null)
                return false;

            employee.Name = employeeDto._Name;
            employee.Credentials.Username = employeeDto._Username;
            employee.Role = employeeDto._Role;

            // An empty password means "keep the current one".
            if (!string.IsNullOrWhiteSpace(employeeDto._Password))
                employee.Credentials.Password = employeeDto._Password;


            employee.Address.Street = employeeDto._Address._Street;
            employee.Address.City = employeeDto._Address._City;
            employee.Address.PostalCode = employeeDto._Address._PostalCode;

            await _repository.UpdateEmployee(employee);

            return true;
        }
    }
}