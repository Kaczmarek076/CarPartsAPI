using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Domain.Entities
{
    public class Employee
    {
        public string Id;
        public string Name;
        public EmployeeRoles Role;
        public EmployeeCredentials Credentials;
        public Address Address;

        public Employee(string id, string name, EmployeeRoles role, EmployeeCredentials credentials, Address address)
        {
            Id = id;
            Name = name;
            Role = role;
            Credentials = credentials;
            Address = address;
        }

        public string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Role: {Role}, Username: {Credentials.Username}, Address: {Address.Street} {Address.City} {Address.PostalCode}";
        }
    }
}
