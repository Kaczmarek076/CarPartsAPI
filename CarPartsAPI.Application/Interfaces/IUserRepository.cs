using CarPartsAPI.Domain.Entities;

namespace CarPartsAPI.Application.Interfaces
{

    public interface IUserRepository
    {
        Task<List<Employee>> GetEmployees();
        public Task AddEmployee(Employee employee);
    }
}
