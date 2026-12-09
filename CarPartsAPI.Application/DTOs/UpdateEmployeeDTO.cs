namespace CarPartsAPI.Application.DTOs
{
    public class UpdateEmployeeDTO
    {
        // Medarbejderens navn.
        public string _Name { get; set; } = string.Empty;

        // Medarbejderens nye adgangskode.
        // Null betyder, at adgangskoden ikke skal ændres.
        public string? _Password { get; set; }
    }
}