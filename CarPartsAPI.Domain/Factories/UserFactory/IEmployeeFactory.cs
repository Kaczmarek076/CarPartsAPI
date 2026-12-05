using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Factories
{
    public interface IEmployeeFactory
    {
        public Employee CreateEmployee(string name, EmployeeRoles role, string username, string password, string street, string city, string postalCode);
    }
}
