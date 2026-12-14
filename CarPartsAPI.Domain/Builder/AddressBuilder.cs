

using CarPartsAPI.Domain.ValueObjects;

namespace CarPartsAPI.Domain.Builder
{
    /// <summary>
    /// Builds <see cref="Address"/> instances using a fluent interface.
    /// </summary>
    internal class AddressBuilder
    {

        private string _Street;
        private string _City;
        private string _PostalCode;

        private AddressBuilder() { }


        /// <summary>
        /// Creates a new, empty address builder.
        /// </summary>
        /// <returns>A new <see cref="AddressBuilder"/>.</returns>
        public static AddressBuilder Create()
        {
            return new AddressBuilder();
        }




        /// <summary>
        /// Sets the street.
        /// </summary>
        /// <param name="street">The street name and number.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public AddressBuilder WithStreet(string street)
        {
            _Street = street;
            return this;
        }



        /// <summary>
        /// Sets the city.
        /// </summary>
        /// <param name="city">The city name.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public AddressBuilder WithCity(string city)
        {
            _City = city;
            return this;
        }



        /// <summary>
        /// Sets the postal code.
        /// </summary>
        /// <param name="postalCode">The postal code.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public AddressBuilder WithPostalCode(string postalCode)
        {
            _PostalCode = postalCode;
            return this;
        }



        /// <summary>
        /// Creates an <see cref="Address"/> from the values set so far.
        /// </summary>
        /// <returns>A new <see cref="Address"/>.</returns>
        public Address Build()
        {
            return new Address(_Street, _City, _PostalCode);
        }
    }
}