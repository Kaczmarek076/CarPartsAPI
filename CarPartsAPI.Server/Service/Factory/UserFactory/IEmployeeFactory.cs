using CarPartsAPI.Server.Model.User;
using CarPartsAPI.Server.Model.Users;

namespace CarPartsAPI.Server.Service.Factory.UserFactory
{
    internal interface IEmployeeFactory
    {
        public Employee CreateEmployee(string name, EmployeeRoles role, string username, string password, string street, string city, string postalCode);
    }
}
