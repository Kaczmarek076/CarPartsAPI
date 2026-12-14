using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;


namespace CarPartsAPI.Application.DTOs
{
    /// <summary>
    /// Represents employee data used by application services and API responses.
    /// </summary>
    public class EmployeeDTO
    {
        public string _Id { get; set; }
        public string _Name { get; set; }

        /// <summary>
        /// Gets or sets the employee role.
        /// </summary>
        public EmployeeRoles _Role { get; set; }

        /// <summary>
        /// Gets or sets the employee credentials.
        /// </summary>
        public EmployeeCredentialsDTO _Credentials { get; set; } = new EmployeeCredentialsDTO();

        /// <summary>
        /// Gets or sets the employee address.
        /// </summary>
        public AddressDTO _Address { get; set; } = new AddressDTO();

        public EmployeeDTO() { }

        /// <summary>
        /// Initializes an employee DTO from an employee domain entity.
        /// </summary>
        /// <param name="employee">The employee entity to copy.</param>
        public EmployeeDTO(Employee employee)
        {
            _Id = employee.Id;
            _Name = employee.Name;
            _Role = employee.Role;

            _Credentials = new EmployeeCredentialsDTO
            {
                _Username = employee.Credentials.Username,
                _Password = employee.Credentials.Password
            };

            _Address = new AddressDTO
            {
                _Street = employee.Address.Street,
                _City = employee.Address.City,
                _PostalCode = employee.Address.PostalCode
            };
        }
    }
}
