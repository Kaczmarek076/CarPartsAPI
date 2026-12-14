using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Application.UseCases.Auth
{
    /// <summary>
    /// Use case for authenticating an employee with their credentials.
    /// </summary>
    public class Login
    {
        private readonly ILoginRepository _loginRepository;


        /// <summary>
        /// Initializes the login use case.
        /// </summary>
        /// <param name="loginRepository">The repository used to verify employee credentials.</param>
        public Login(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }



        /// <summary>
        /// Looks up the employee matching the given credentials.
        /// </summary>
        /// <param name="credentials">The username and password to verify.</param>
        /// <returns>
        /// A task that resolves to the matching employee, or <c>null</c> if the credentials are invalid.
        /// </returns>
        public async Task<Employee?> FindEmployee(EmployeeCredentialsDTO credentials)
        {
            var employee = await _loginRepository.LoginSuccesfull(
                new EmployeeCredentials(credentials._Username, credentials._Password));

            return employee;
        }
    }
}
