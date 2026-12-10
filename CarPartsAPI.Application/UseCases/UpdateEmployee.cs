using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Application.UseCases
{
    public class UpdateEmployee
    {
        private readonly IEmployeeRepository _repository;

        // Constructor injection.
        // Modtager repository gennem Dependency Injection.
        public UpdateEmployee(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        // Opdaterer en eksisterende medarbejder ud fra ID.
        public async Task<bool> Execute(
            string id, UpdateEmployeeDTO employeeDto)
        {
            // Kontrollerer, at medarbejderens ID er angivet.
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Employee ID is required");

            // Kontrollerer, at medarbejderens navn er angivet.
            if (string.IsNullOrWhiteSpace(employeeDto._Name))
                throw new ArgumentException("Name is required");

            // Kontrollerer, at medarbejderens brugernavn er angivet.
            if (string.IsNullOrWhiteSpace(employeeDto._Username))
                throw new ArgumentException("Username is required");

            // Kontrollerer, at medarbejderens rolle er gyldig.
            if (!Enum.IsDefined(employeeDto._Role))
                throw new ArgumentException("Invalid employee role");

            // Kontrollerer, at adresseobjektet er modtaget.
            if (employeeDto._Address == null)
                throw new ArgumentException("Address is required");

            // Henter den eksisterende medarbejder fra repository.
            var employee = await _repository.GetEmployeeById(id);

            // Returnerer false, hvis medarbejderen ikke findes.
            if (employee == null)
                return false;

            // Opdaterer medarbejderens navn.
            employee._Name = employeeDto._Name;

            // Opdaterer medarbejderens brugernavn.
            employee._Credentials._Username = employeeDto._Username;

            // Opdaterer medarbejderens rolle.
            employee._Role = employeeDto._Role;

            // Opdaterer kun adgangskoden, hvis administratoren
            // har indtastet en adgangskode.
            // Ellers bevares den eksisterende adgangskode.
            if (!string.IsNullOrWhiteSpace(employeeDto._Password))
            {
                employee._Credentials._Password =
                    employeeDto._Password;
            }

            // Opdaterer medarbejderens adresse.
            employee._Address._Street =
                employeeDto._Address._Street;

            // Opdaterer medarbejderens by.
            employee._Address._City =
                employeeDto._Address._City;

            // Opdaterer medarbejderens postnummer.
            employee._Address._PostalCode =
                employeeDto._Address._PostalCode;

            // Gemmer den opdaterede medarbejder i databasen.
            await _repository.UpdateEmployee(employee);

            // Returnerer true, når repository-kaldet er gennemført.
            return true;
        }
    }
}