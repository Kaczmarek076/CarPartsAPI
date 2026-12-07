using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Application.DTOs
{
    public class AddressDTO
    {
        public string _Street { get; set; } = "";
        public string _City { get; set; } = "";
        public string _PostalCode { get; set; } = "";
    }
}
