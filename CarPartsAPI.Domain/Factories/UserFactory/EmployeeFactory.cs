using CarPartsAPI.Domain.Builder;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Factories
{
    /// <summary>
    /// Creates <see cref="Employee"/> instances, assigning each a newly generated ID.
    /// </summary>
    public class EmployeeFactory : IEmployeeFactory
    {
        public Employee CreateEmployee(string name, EmployeeRoles role, string username, string password, string street, string city, string postalCode)
        {
            return EmployeeBuilder.Create()
                .WithId(Guid.NewGuid().ToString())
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
