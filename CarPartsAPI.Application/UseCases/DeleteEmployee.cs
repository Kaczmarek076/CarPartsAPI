using CarPartsAPI.Application.Interfaces;

namespace CarPartsAPI.Application.UseCases
{
    /// <summary>
    /// Use case for deleting an employee.
    /// </summary>
    public class DeleteEmployee
    {
        private readonly IEmployeeRepository _repository;


        /// <summary>
        /// Initializes the delete-employee use case.
        /// </summary>
        /// <param name="repository">The repository used to delete the employee.</param>
        public DeleteEmployee(IEmployeeRepository repository)
        {
            _repository = repository;
        }




        /// <summary>
        /// Deletes the employee with the given ID.
        /// </summary>
        /// <param name="id">The ID of the employee to delete.</param>
        /// <returns>
        /// A task that resolves to <c>true</c> if an employee was deleted,
        /// or <c>false</c> if no employee with that ID was found.
        /// </returns>
        /// <exception cref="ArgumentException">Thrown when the ID is null, empty, or whitespace.</exception>
        public async Task<bool> Execute(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Employee ID is required");

            return await _repository.DeleteEmployee(id);
        }
    }
}