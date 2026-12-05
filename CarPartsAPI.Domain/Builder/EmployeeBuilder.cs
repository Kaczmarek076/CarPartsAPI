

using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Domain.Builder
{
    internal class EmployeeBuilder
    {
        private string _Id;
        private string _Name;
        private EmployeeRoles _Role;
        private EmployeeCredentials _Credentials;
        private Address _Address;

        private EmployeeBuilder() { }

        public static EmployeeBuilder Create()
        {
            return new EmployeeBuilder();
        }

        public EmployeeBuilder WithId()
        {
            _Id = new Guid().ToString();
            return this;
        }

        public EmployeeBuilder WithName(string name)
        {
            _Name = name;
            return this;
        }

        public EmployeeBuilder WithRole(EmployeeRoles role)
        {
            _Role = role;
            return this;
        }

        public EmployeeBuilder WithCredentials(EmployeeCredentials credentials)
        {
            _Credentials = credentials;
            return this;
        }

        public EmployeeBuilder WithAddress(Address address)
        {
            _Address = address;
            return this;
        }
        public Employee Build()
        {
            return new Employee(_Id, _Name, _Role, _Credentials, _Address);
        }
    }
}
