using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Application.DTOs
{
    public class UpdateEmployeeDTO
    {
        // Medarbejderens fulde navn.
        public string _Name { get; set; } = string.Empty;

        // Medarbejderens brugernavn.
        public string _Username { get; set; } = string.Empty;

        // Medarbejderens adgangskode.
        // Null eller tom betyder, at adgangskoden ikke ændres.
        public string? _Password { get; set; }

        // Medarbejderens rolle i systemet.
        public EmployeeRoles _Role { get; set; }

        // Medarbejderens adresse.
        public AddressDTO _Address { get; set; } = new AddressDTO();
    }
}