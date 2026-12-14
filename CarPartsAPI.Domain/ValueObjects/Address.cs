
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Domain.ValueObjects
{
    /// <summary>
    /// A postal address.
    /// </summary>
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }


        /// <summary>
        /// Initializes a new address.
        /// </summary>
        /// <param name="street">The street name and number.</param>
        /// <param name="city">The city.</param>
        /// <param name="postalCode">The postal code.</param>
        public Address(string street, string city, string postalCode)
        {
            Street = street;
            City = city;
            PostalCode = postalCode;
        }
    }
}
