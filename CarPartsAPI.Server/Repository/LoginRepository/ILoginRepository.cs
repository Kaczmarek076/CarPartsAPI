using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model.Users;

namespace CarPartsAPI.Server.Repository.LoginRepository
{
    internal interface ILoginRepository
    {
        public bool LoginSuccesfull(EmployeeCredentials credentials);
    }
}
