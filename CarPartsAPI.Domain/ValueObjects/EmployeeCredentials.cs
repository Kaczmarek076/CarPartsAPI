

namespace CarPartsAPI.Domain.ValueObjects
{
    public class EmployeeCredentials
    {
        
        public string Username { get; set; }
        public string Password { get; set; }
     
        public EmployeeCredentials(string username, string password)
        {
            Username = username;
            Password = password;
        }


    }
}
