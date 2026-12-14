using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarPartsAPI.Application.UseCases
{
    /// <summary>
    /// Use case for retrieving all employees.
    /// </summary>
    public class GetEmployees
    {
        private readonly IEmployeeRepository _repository;

        /// <summary>
        /// Initializes the get-employees use case.
        /// </summary>
        /// <param name="repository">The repository used to retrieve employees.</param>
        public GetEmployees(IEmployeeRepository repository)
        {
            _repository = repository;
        }




        /// <summary>
        /// Retrieves all employees and maps each one to a read DTO.
        /// </summary>
        /// <returns>
        /// A task that resolves to a list of employee DTOs, or an empty list if there are no employees.
        /// </returns>
        public async Task<List<EmployeeReadDTO>> Execute()
        {
            var employees = await _repository.GetEmployees();
            var employeeDtos = new List<EmployeeReadDTO>();

            foreach (var employee in employees)
            {
                employeeDtos.Add(new EmployeeReadDTO(employee));
            }

            return employeeDtos;
        }
    }
}