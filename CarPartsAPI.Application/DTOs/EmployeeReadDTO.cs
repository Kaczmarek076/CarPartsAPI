using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Application.DTOs
{
    /// <summary>
    /// Represents employee data exposed to API clients.
    /// </summary>
    public class EmployeeReadDTO
    {
        public string _Id { get; set; }
        public string _Name { get; set; }
        public string _Username { get; set; }
        public string _Password { get; set; }

        /// <summary>
        /// Gets or sets the employee's address.
        /// </summary>
        public AddressDTO _Address { get; set; }
        /// <summary>
        /// Gets or sets the employee's role in the system.
        /// </summary>
        public EmployeeRoles _Role { get; set; }



        /// <summary>
        /// Initializes an employee read DTO from an employee domain entity.
        /// </summary>
        /// <param name="employee">The employee entity to convert.</param>
        public EmployeeReadDTO(Employee employee)
        {
            _Id = employee.Id;
            _Name = employee.Name;
            _Role = employee.Role;
            _Username = employee.Credentials.Username;
            _Password = employee.Credentials.Password;

            _Address = new AddressDTO
            {
                _Street = employee.Address.Street,
                _City = employee.Address.City,
                _PostalCode = employee.Address.PostalCode
            };
        }
    }
}