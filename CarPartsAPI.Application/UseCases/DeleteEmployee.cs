using CarPartsAPI.Application.Interfaces;

namespace CarPartsAPI.Application.UseCases
{
    public class DeleteEmployee
    {
        private readonly IEmployeeRepository _repository;

        // Constructor injection.
        // Modtager repository gennem Dependency Injection.
        public DeleteEmployee(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        // Sletter en medarbejder ud fra medarbejderens ID.
        public async Task<bool> Execute(string id)
        {
            // Kontrollerer, at der er modtaget et gyldigt ID.
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Employee ID is required");

            // Kalder repository, som håndterer sletningen i MongoDB.
            return await _repository.DeleteEmployee(id);
        }
    }
}