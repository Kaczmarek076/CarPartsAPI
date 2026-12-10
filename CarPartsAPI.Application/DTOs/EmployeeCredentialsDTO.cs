using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Application.DTOs
{
    public class EmployeeCredentialsDTO
    {
        public string _Username { get; set; } = "";
        public string _Password { get; set; } = "";

        public EmployeeCredentialsDTO() { }

        public EmployeeCredentialsDTO(EmployeeCredentials credentials)
        {
            _Username = credentials.Username;
            _Password = credentials.Password;
        }
      
    }
}
