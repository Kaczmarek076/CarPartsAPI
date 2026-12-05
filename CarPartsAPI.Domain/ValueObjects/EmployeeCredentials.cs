

namespace CarPartsAPI.Domain.ValueObjects
{
    public class EmployeeCredentials
    {
        
        public string _Username { get; set; }
        public string _Password { get; set; }
     
        public EmployeeCredentials(string username, string password)
        {
            _Username = username;
            _Password = password;
        }


    }
}
