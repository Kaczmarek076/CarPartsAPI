using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model.User;

namespace CarPartsAPI.Server.Service.Factory.UserFactory
{
    internal class EmployeeFactory : IEmployeeFactory
    {
        public Employee CreateEmployee(string name, string userName, string password)
        {
            /*
            switch (EmployeeRoles)
            {
                case EmployeeRoles.Admin:
                    return new AdminEmployee(name, userName, password);

                case EmployeeRoles.Mechanic:
                    return new MechanicEmployee(name, userName, password);

                default:
                    throw new NotImplementedException("Not Valid Input");
            }
            */
            return null;
        }
    }
}
