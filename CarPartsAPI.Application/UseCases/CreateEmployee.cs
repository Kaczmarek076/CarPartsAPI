using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.Factories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.UseCases
{
    /// <summary>
    /// Coordinates validation and persistence when creating an employee.
    /// </summary>
    public class CreateEmployee
    {
        private readonly IEmployeeRepository _repository;

        private readonly IEmployeeFactory _factory;


        /// <summary>
        /// Initializes the create-employee use case.
        /// </summary>
        /// <param name="repository">The employee repository used to persist the created employee.</param>
        /// <param name="factory">The factory used to create the employee domain entity.</param>
        public CreateEmployee(IEmployeeRepository repository, IEmployeeFactory factory)
        {
            _repository = repository;
            _factory = factory;
        }



        /// <summary>
        /// Validates employee data, creates an employee domain entity, and persists it.
        /// </summary>
        /// <param name="employeeDto">The employee data to create.</param>
        /// <exception cref="ArgumentException">Thrown when required fields are missing or the role is invalid.</exception>
        public async Task Execute(EmployeeDTO employeeDto)
        {
            if (string.IsNullOrWhiteSpace(employeeDto._Name))
                throw new ArgumentException("Name is required");

            if (string.IsNullOrWhiteSpace(employeeDto._Credentials._Username) ||
                string.IsNullOrWhiteSpace(employeeDto._Credentials._Password))
                throw new ArgumentException("Username and password are required");

            if (!Enum.IsDefined(typeof(EmployeeRoles), employeeDto._Role))
                throw new ArgumentException("Invalid role");

            var employee = _factory.CreateEmployee(employeeDto._Name, employeeDto._Role, employeeDto._Credentials._Username,
               employeeDto._Credentials._Password, employeeDto._Address._Street, employeeDto._Address._City, employeeDto._Address._PostalCode);

            await _repository.CreateEmployee(employee);
        }


    }
}
