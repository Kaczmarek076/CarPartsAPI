using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Domain.Builder
{
    /// <summary>
    /// Builds <see cref="Employee"/> instances using a fluent interface.
    /// </summary>
    internal class EmployeeBuilder
    {
        private string _Id;
        private string _Name;
        private EmployeeRoles _Role;
        private EmployeeCredentials _Credentials;
        private Address _Address;

        private EmployeeBuilder() { }

        /// <summary>
        /// Creates a new, empty employee builder.
        /// </summary>
        /// <returns>A new <see cref="EmployeeBuilder"/>.</returns>
        public static EmployeeBuilder Create()
        {
            return new EmployeeBuilder();
        }



        /// <summary>
        /// Sets the employee ID.
        /// </summary>
        /// <param name="id">The unique ID of the employee.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public EmployeeBuilder WithId(string id)
        {
            _Id = id;
            return this;
        }



        /// <summary>
        /// Sets the employee's name.
        /// </summary>
        /// <param name="name">The employee's full name.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public EmployeeBuilder WithName(string name)
        {
            _Name = name;
            return this;
        }



        /// <summary>
        /// Sets the employee's role.
        /// </summary>
        /// <param name="role">The role the employee has.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public EmployeeBuilder WithRole(EmployeeRoles role)
        {
            _Role = role;
            return this;
        }



        /// <summary>
        /// Sets the employee's login credentials.
        /// </summary>
        /// <param name="credentials">The employee's username and password.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public EmployeeBuilder WithCredentials(EmployeeCredentials credentials)
        {
            _Credentials = credentials;
            return this;
        }



        /// <summary>
        /// Sets the employee's address.
        /// </summary>
        /// <param name="address">The employee's address.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public EmployeeBuilder WithAddress(Address address)
        {
            _Address = address;
            return this;
        }



        /// <summary>
        /// Creates an <see cref="Employee"/> from the values set so far.
        /// </summary>
        /// <returns>A new <see cref="Employee"/>.</returns>
        public Employee Build()
        {
            return new Employee(_Id, _Name, _Role, _Credentials, _Address);
        }
    }
}