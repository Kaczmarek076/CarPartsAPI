using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Server.Model.Users;
using CarPartsAPI.Server.Service.Factory.UserFactory;

namespace CarPartsAPI.Server.Model.User
{
    internal abstract class Employee
    {
        string _Id;
        string _Name;
        EmployeeRoles _Role;
        EmployeeCredentials _Credentials;
        Address _Address;

        //Login token (JWT) bool isLoggedIn;?

        /*
     {

	"name": "Alex",
	"age": 29,
	"isActive": true,
	"authorization": ["Python", "SQL"],
	"address": {
		"city": "Copenhagen",
		"country": "Denmark"
	}
}
         */
    }
}
