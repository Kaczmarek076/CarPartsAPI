using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Application.DTOs
{
    /// <summary>
    /// Contains the employee fields that can be updated.
    /// </summary>
    public class UpdateEmployeeDTO
    {
        public string _Name { get; set; } = string.Empty;
        public string _Username { get; set; } = string.Empty;
        public string? _Password { get; set; }

        /// <summary>
        /// Gets or sets the employee's role in the system.
        /// </summary>
        public EmployeeRoles _Role { get; set; }

        /// <summary>
        /// Gets or sets the employee's address.
        /// </summary>
        public AddressDTO _Address { get; set; } = new AddressDTO();
    }
}