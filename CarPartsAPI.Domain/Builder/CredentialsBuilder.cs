using CarPartsAPI.Server.Model.Users;

namespace CarPartsAPI.Server.Service.Builder
{
    internal class CredentialsBuilder
    {

        private string _Username;
        private string _Password;
        private CredentialsBuilder() { }
        
        public static CredentialsBuilder Create()
        {
            return new CredentialsBuilder();
        }
       
        public CredentialsBuilder WithUsername(string username)
        {
            _Username = username;
            return this;
        }
       
        public CredentialsBuilder WithPassword(string password)
        {
            _Password = password;
            return this;
        }
        
        public EmployeeCredentials Build()
        {
            return new EmployeeCredentials(_Username, _Password);
        }


    }
}
