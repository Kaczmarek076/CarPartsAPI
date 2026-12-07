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
            _VinNumber = product._VinNumber;
            _Name = product._Name;
            _Price = product._Price;
            _ProductState = product._ProductState;
            _Brand = product._Brand;
            _Model = product._Model;
            _Year = product._Year;
        }  
        

        public string ToString()
        {
            return $"VinNumber: {_VinNumber}, Name: {_Name}, Price: {_Price}, ProductState: {_ProductState}, Brand: {_Brand}, Model: {_Model}, Year: {_Year}";
        }
    }
}
