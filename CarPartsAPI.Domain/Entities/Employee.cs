using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Domain.ValueObjects;
using MongoDB.Bson.Serialization.Attributes;

namespace CarPartsAPI.Server.Model.User
{
    internal class Employee
    {
        [BsonId]
        [BsonElement("Id")]
        public string _Id;
        [BsonElement("Name")]
        public string _Name;
        [BsonElement("Role")]
        public EmployeeRoles _Role;
        [BsonElement("Credentials")]
        public EmployeeCredentials _Credentials;
        [BsonElement("Address")]
        public Address _Address;

        public Employee(string name, EmployeeRoles role, EmployeeCredentials credentials, Address address)
        {
            _Id = Guid.NewGuid().ToString();
            _Name = name;
            _Role = role;
            _Credentials = credentials;
            _Address = address;
        }

    }
}
