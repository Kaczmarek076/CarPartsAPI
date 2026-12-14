using System.Net.Http.Json;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Application.DTOs
{
    /// <summary>
    /// Represents product data used by application services and API responses.
    /// </summary>
    public class ProductDTO
    {
        public string _VinNumber { get; set; }
        public string _Name { get; set; }
        public decimal _Price { get; set; }
        public string _Brand { get; set; }
        public string _Model { get; set; }
        public int _Year { get; set; }

        /// <summary>
        /// Gets or sets the product state.
        /// </summary>
        public ProductState _ProductState { get; set; }
        /// <summary>
        /// Initializes a new empty product DTO.
        /// </summary>
        public ProductDTO() { }

        /// <summary>
        /// Initializes a product DTO from a product domain entity.
        /// </summary>
        /// <param name="product">The product entity to convert.</param>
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
    }
}
