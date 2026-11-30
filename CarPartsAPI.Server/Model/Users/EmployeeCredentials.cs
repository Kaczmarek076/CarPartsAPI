using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Server.Model.Users
{
    internal class EmployeeCredentials
    {
        private object username;
        private object password;

        public EmployeeCredentials(object username, object password)
        {
            this.username = username;
            this.password = password;
        }

        string _Username { get; set; }
        string _Password { get; set; }
    }
}
