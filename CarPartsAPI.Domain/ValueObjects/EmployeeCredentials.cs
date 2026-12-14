

namespace CarPartsAPI.Domain.ValueObjects
{
    /// <summary>
    /// The username and password an employee uses to log in.
    /// </summary>
    public class EmployeeCredentials
    {
        
        public string Username { get; set; }
        public string Password { get; set; }


        /// <summary>
        /// Initializes new login credentials.
        /// </summary>
        /// <param name="username">The username the employee logs in with.</param>
        /// <param name="password">The employee's password.</param>
        public EmployeeCredentials(string username, string password)
        {
            Username = username;
            Password = password;
        }


    }
}
