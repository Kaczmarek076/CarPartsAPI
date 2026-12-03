using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Server.Endpoints.DTO
{
    internal class ProductDTO
    {
        public string Title { get; set; } = string.Empty;
        
        public decimal Price { get; set; }
        
        public int State { get; set; }
        
        public string Vin { get; set; } = string.Empty;
        
        public string Brand { get; set; } = string.Empty;
        
        public string Model { get; set; } = string.Empty;
        
        public int Year { get; set; }
    
    }
}
