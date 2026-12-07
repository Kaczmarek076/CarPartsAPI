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
    public class CreateEmployee
    {

        private readonly IEmployeeRepository _repository;
        private readonly IEmployeeFactory _factory;

        public CreateEmployee(IEmployeeRepository repository, IEmployeeFactory factory)
        {
            _repository = repository;
            _factory = factory;
        }

        public async Task Execute(EmployeeDTO employeeDto)
        {
            if (string.IsNullOrWhiteSpace(employeeDto._Name))
                throw new ArgumentException("Name is required");

            if (string.IsNullOrWhiteSpace(employeeDto._Credentials._Username) ||
                string.IsNullOrWhiteSpace(employeeDto._Credentials._Password))
                throw new ArgumentException("Username and password are required");

            if (!Enum.IsDefined(typeof(EmployeeRoles), employeeDto._Role))
                throw new ArgumentException("Invalid role");


            var employee = _factory.CreateEmployee(
               employeeDto._Name,
               employeeDto._Role,
               employeeDto._Credentials._Username,
               employeeDto._Credentials._Password,
               employeeDto._Address._Street,
               employeeDto._Address._City,
               employeeDto._Address._PostalCode);

            await _repository.CreateEmployee(employee);
        }


    }
}
