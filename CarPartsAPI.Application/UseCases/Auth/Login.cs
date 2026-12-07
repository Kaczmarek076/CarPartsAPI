using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Application.UseCases.Auth
{
    public class Login
    {
        readonly ILoginRepository _loginRepository;

        public Login(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }
        public async Task<Employee?> FindEmployee(EmployeeCredentials credentials)
        {
            var employee = await _loginRepository.LoginSuccesfull(credentials);
            return employee;
        }

    }
}
