using CarPartsAPI.Server.Model.Users;

namespace CarPartsAPI.Server.Service.Builder
{
    internal class AddressBuilder
    {

        private string _Street;
        private string _City;
        private string _PostalCode;
   
        private AddressBuilder() { }
        public static AddressBuilder Create()
        {
            return new AddressBuilder();
        }
        public AddressBuilder WithStreet(string street)
        {
            _Street = street;
            return this;
        }
        public AddressBuilder WithCity(string city)
        {
            _City = city;
            return this;
        }
        public AddressBuilder WithPostalCode(string postalCode)
        {
            _PostalCode = postalCode;
            return this;
        }
      
        public Address Build()
        {
            return new Address(_Street, _City, _PostalCode);
        }


    }
}
