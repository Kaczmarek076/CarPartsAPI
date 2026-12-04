using CarPartsAPI.Server.Model.User;

namespace CarPartsAPI.Server.Repository.UserRepository
{
    internal interface IUserRepository
    {
        Task<List<Employee>> GetEmployees();
        public Task AddEmployee(Employee employee);
    }
}
