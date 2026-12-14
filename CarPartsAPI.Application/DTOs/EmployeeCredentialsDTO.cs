using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Application.DTOs
{
    /// <summary>
    /// Contains the credentials used to identify an employee.
    /// </summary>
    public class EmployeeCredentialsDTO
    {
        public string _Username { get; set; } = "";
        public string _Password { get; set; } = "";

        public EmployeeCredentialsDTO() { }

        /// <summary>
        /// Initializes an employee credentials DTO from a domain value object.
        /// </summary>
        /// <param name="credentials">The employee credentials to copy.</param>
        public EmployeeCredentialsDTO(EmployeeCredentials credentials)
        {
            _Username = credentials.Username;
            _Password = credentials.Password;
        }

    }
}
