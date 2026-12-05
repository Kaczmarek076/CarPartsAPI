using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Domain.Entities
{
    public class Employee
    {
        public string _Id;
        public string _Name;
        public EmployeeRoles _Role;
        public EmployeeCredentials _Credentials;
        public Address _Address;

        public Employee(string id, string name, EmployeeRoles role, EmployeeCredentials credentials, Address address)
        {
            _Id = id;
            _Name = name;
            _Role = role;
            _Credentials = credentials;
            _Address = address;
        }

    }
}
