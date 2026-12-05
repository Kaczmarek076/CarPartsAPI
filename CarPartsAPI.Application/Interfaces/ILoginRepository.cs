

using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Application.Interfaces
{
    public interface ILoginRepository
    {
        public Task<Employee?> LoginSuccesfull(EmployeeCredentials credentials);
    }
}
