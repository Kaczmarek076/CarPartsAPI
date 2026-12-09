using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;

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

            // Henter den eksisterende medarbejder fra repository.
            var employee = await _repository.GetEmployeeById(id);

            // Returnerer false, hvis medarbejderen ikke findes.
            if (employee == null)
                return false;

            // Opdaterer medarbejderens navn.
            employee._Name = employeeDto._Name;

            // Opdaterer kun adgangskoden, hvis administratoren
            // har indtastet en ny adgangskode.
            // Ellers bevares den eksisterende adgangskode.
            if (!string.IsNullOrWhiteSpace(employeeDto._Password))
            {
                employee._Credentials._Password = employeeDto._Password;
            }

            // Gemmer den opdaterede medarbejder i databasen.
            await _repository.UpdateEmployee(employee);

            // Returnerer true, når repository-kaldet er gennemført.
            return true;
        }
    }
}