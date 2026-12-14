using CarPartsAPI.Domain.ValueObjects;


namespace CarPartsAPI.Domain.Builder
{
    /// <summary>
    /// Builds <see cref="EmployeeCredentials"/> instances using a fluent interface.
    /// </summary>
    internal class CredentialsBuilder
    {

        private string _Username;
        private string _Password;
        private CredentialsBuilder() { }


        /// <summary>
        /// Creates a new, empty credentials builder.
        /// </summary>
        /// <returns>A new <see cref="CredentialsBuilder"/>.</returns>
        public static CredentialsBuilder Create()
        {
            return new CredentialsBuilder();
        }



        /// <summary>
        /// Sets the username.
        /// </summary>
        /// <param name="username">The employee's username.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public CredentialsBuilder WithUsername(string username)
        {
            _Username = username;
            return this;
        }



        /// <summary>
        /// Sets the password.
        /// </summary>
        /// <param name="password">The employee's password.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public CredentialsBuilder WithPassword(string password)
        {
            _Password = password;
            return this;
        }



        /// <summary>
        /// Creates an <see cref="EmployeeCredentials"/> from the values set so far.
        /// </summary>
        /// <returns>A new <see cref="EmployeeCredentials"/>.</returns>
        public EmployeeCredentials Build()
        {
            return new EmployeeCredentials(_Username, _Password);
        }
    }
}
