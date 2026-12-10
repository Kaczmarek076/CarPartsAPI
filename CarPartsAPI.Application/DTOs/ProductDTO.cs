using System.Net.Http.Json;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Application.DTOs
{
    public class ProductDTO
    {
        public string _VinNumber { get; set; }
        public string _Name { get; set; }
        public decimal _Price { get; set; }
        public ProductState _ProductState { get; set; }
        public string _Brand { get; set; }
        public string _Model { get; set; }
        public int _Year { get; set; }

        public ProductDTO() { }

        public ProductDTO(Product product)
        {
            _VinNumber = product.VinNumber;
            _Name = product.Name;
            _Price = product.Price;
            _ProductState = product.ProductState;
            _Brand = product.Brand;
            _Model = product.Model;
            _Year = product.Year;
        }  
        

        public string ToString()
        {
            return $"VinNumber: {_VinNumber}, Name: {_Name}, Price: {_Price}, ProductState: {_ProductState}, Brand: {_Brand}, Model: {_Model}, Year: {_Year}";
        }
    }
}
