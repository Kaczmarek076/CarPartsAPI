using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Application.DTOs
{
    public class EmployeeReadDTO
    {
        // Medarbejderens unikke ID.
        public string _Id { get; set; }

        // Medarbejderens fulde navn.
        public string _Name { get; set; }

        // Medarbejderens rolle i systemet.
        public EmployeeRoles _Role { get; set; }

        // Medarbejderens brugernavn.
        public string _Username { get; set; }

        // Medarbejderens adgangskode.
        public string _Password { get; set; }

        // Medarbejderens adresse.
        public AddressDTO _Address { get; set; }

        // Constructor, som konverterer en Employee Entity
        // til en DTO, der kan sendes til klienten.
        public EmployeeReadDTO(Employee employee)
        {
            _Id = employee.Id;
            _Name = employee.Name;
            _Role = employee.Role;
            _Username = employee.Credentials.Username;

            // Henter medarbejderens eksisterende adgangskode.
            _Password = employee.Credentials.Password;

            _Address = new AddressDTO
            {
                _Street = employee.Address.Street,
                _City = employee.Address.City,
                _PostalCode = employee.Address.PostalCode
            };
        }
    }
}