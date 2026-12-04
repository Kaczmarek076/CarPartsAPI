using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Domain.ValueObjects
{
    internal class Address
    {
        [BsonElement("Street")]
        string _Street { get; set; }
        [BsonElement("City")]
        string _City { get; set; }
        [BsonElement("PostalCode")]
        string _PostalCode { get; set; }

        public Address(string street, string city, string postalCode)
        {
            _Street = street;
            _City = city;
            _PostalCode = postalCode;
        }
    }
}
