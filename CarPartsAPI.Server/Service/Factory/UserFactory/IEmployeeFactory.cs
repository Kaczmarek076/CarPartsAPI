using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model.User;

namespace CarPartsAPI.Server.Service.Factory.UserFactory
{
    internal interface IEmployeeFactory
    {
        public Employee CreateEmployee(string name, string userName, string password); //Login token (JWT) bool isLoggedIn;?
    }
}
