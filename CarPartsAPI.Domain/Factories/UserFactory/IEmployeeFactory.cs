using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Factories
{
    /// <summary>
    /// Creates new <see cref="Employee"/> instances.
    /// </summary>
    public interface IEmployeeFactory
    {
        /// <summary>
        /// Creates a new employee from the given details.
        /// </summary>
        /// <param name="name">The employee's full name.</param>
        /// <param name="role">The employee's role.</param>
        /// <param name="username">The username the employee logs in with.</param>
        /// <param name="password">The employee's password.</param>
        /// <param name="street">The street name and number of the employee's address.</param>
        /// <param name="city">The city of the employee's address.</param>
        /// <param name="postalCode">The postal code of the employee's address.</param>
        /// <returns>A new <see cref="Employee"/>.</returns>
        Employee CreateEmployee(string name, EmployeeRoles role, string username, string password, string street, string city, string postalCode);
    }
}
