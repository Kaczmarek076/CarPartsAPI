using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Domain.Entities
{
    /// <summary>
    /// Represents an employee of the business.
    /// </summary>
    public class Employee
    {
        public string Id;
        public string Name;

        /// <summary>
        /// The role that determines what the employee is allowed to do.
        /// </summary>
        public EmployeeRoles Role;

        /// <summary>
        /// The employee's login credentials.
        /// </summary>
        public EmployeeCredentials Credentials;

        /// <summary>
        /// The employee's home address.
        /// </summary>
        public Address Address;



        /// <summary>
        /// Initializes a new employee.
        /// </summary>
        /// <param name="id">The unique ID of the employee.</param>
        /// <param name="name">The employee's full name.</param>
        /// <param name="role">The employee's role.</param>
        /// <param name="credentials">The employee's login credentials.</param>
        /// <param name="address">The employee's home address.</param>
        public Employee(string id, string name, EmployeeRoles role, EmployeeCredentials credentials, Address address)
        {
            Id = id;
            Name = name;
            Role = role;
            Credentials = credentials;
            Address = address;
        }
    }
}
