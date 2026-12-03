using CarPartsAPI.Server.Model.User;
using CarPartsAPI.Server.Model.Users;
using CarPartsAPI.Server.Service.Builder;

namespace CarPartsAPI.Server.Service.Factory.UserFactory
{
    internal class EmployeeFactory : IEmployeeFactory
    {
        public Employee CreateEmployee(string name, EmployeeRoles role, string username, string password, string street, string city, string postalCode)
        {
            return EmployeeBuilder.Create()
                .WithId()
                .WithName(name)
                .WithRole(role)
                .WithCredentials(CredentialsBuilder.Create()
                    .WithUsername(username)
                    .WithPassword(password)
                    .Build())
                .WithAddress(AddressBuilder.Create()
                    .WithStreet(street)
                    .WithCity(city)
                    .WithPostalCode(postalCode)
                    .Build())
                .Build();
        }
    }
}
