

using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Application.Interfaces
{
    /// <summary>
    /// Defines login authentication operations.
    /// </summary>
    public interface ILoginRepository
    {
        /// <summary>
        /// Attempts to authenticate employee credentials.
        /// </summary>
        /// <param name="credentials">The username and password to authenticate.</param>
        /// <returns>The matching employee when authentication succeeds; otherwise <see langword="null"/>.</returns>
        public Task<Employee?> LoginSuccesfull(EmployeeCredentials credentials);
    }
}
