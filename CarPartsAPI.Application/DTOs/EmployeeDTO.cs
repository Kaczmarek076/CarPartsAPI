using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;


namespace CarPartsAPI.Application.DTOs
{
    public class EmployeeDTO
    {
        public string _Id { get; set; }
        public string _Name { get; set; }
        public EmployeeRoles _Role { get; set; }
        public EmployeeCredentialsDTO _Credentials { get; set; } = new EmployeeCredentialsDTO();
        public AddressDTO _Address { get; set; } = new AddressDTO();

        public EmployeeDTO() { }

        public EmployeeDTO(Employee employee)
        {
            _Id = employee.Id;
            _Name = employee.Name;
            _Role = employee.Role;

            _Credentials = new EmployeeCredentialsDTO
            {
                _Username = employee.Credentials.Username,
                _Password = employee.Credentials.Password
            };

            _Address = new AddressDTO
            {
                _Street = employee.Address.Street,
                _City = employee.Address.City,
                _PostalCode = employee.Address.PostalCode
            };
        }

        public string ToString()
        {
            return $"Id: {_Id}, Name: {_Name}, Role: {_Role}, Username: {_Credentials._Username}, Address: {_Address._Street} {_Address._City} {_Address._PostalCode}";
        }
    }
}
