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
            _Id = employee._Id;
            _Name = employee._Name;
            _Role = employee._Role;
            _Username = employee._Credentials._Username;

            // Henter medarbejderens eksisterende adgangskode.
            _Password = employee._Credentials._Password;

            _Address = new AddressDTO
            {
                _Street = employee._Address._Street,
                _City = employee._Address._City,
                _PostalCode = employee._Address._PostalCode
            };
        }
    }
}