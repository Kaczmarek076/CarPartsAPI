using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

// ny klasse bygget op på samme mode som getpost

namespace CarPartsAPI.Application.UseCases
{
    public class GetEmployees
    {
        private readonly IEmployeeRepository _repository;

        // Constructor injection.
        // Modtager repository gennem Dependency Injection.
        public GetEmployees(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        // Henter alle medarbejdere fra repository.
        public async Task<List<EmployeeReadDTO>> Execute()
        {
            var employees = await _repository.GetEmployees();

            // Opretter en liste til vores DTO-objekter.
            var employeeDtos = new List<EmployeeReadDTO>();

            // Konverterer hver Employee Entity til en DTO.
            foreach (var employee in employees)
            {
                employeeDtos.Add(new EmployeeReadDTO(employee));
            }

            // Returnerer medarbejderne uden adgangskoder.
            return employeeDtos;
        }
    }
}