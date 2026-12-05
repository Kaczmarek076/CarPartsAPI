
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Domain.ValueObjects
{
    public class Address
    {
        public string _Street { get; set; }
        public string _City { get; set; }
        public string _PostalCode { get; set; }

        public Address(string street, string city, string postalCode)
        {
            _Street = street;
            _City = city;
            _PostalCode = postalCode;
        }
    }
}
