using CarPartsAPI.Domain.Enums;


namespace CarPartsAPI.Domain.Entities
{
    /// <summary>
    /// Represents a car part offered for sale, along with the vehicle it belongs to or comes from.
    /// </summary>
    public class Product
    {
        public string VinNumber { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        /// <summary>
        /// The condition of the product.
        /// </summary>
        public ProductState ProductState { get; set; }



        /// <summary>
        /// Initializes a new product.
        /// </summary>
        /// <param name="name">The name of the product.</param>
        /// <param name="price">The price of the product.</param>
        /// <param name="productState">The condition of the product.</param>
        /// <param name="vinNumber">The VIN of the vehicle the product belongs to or comes from.</param>
        /// <param name="brand">The brand of the vehicle.</param>
        /// <param name="model">The model of the vehicle.</param>
        /// <param name="year">The model year of the vehicle.</param>
        public Product(string name, decimal price, ProductState productState, string vinNumber, string brand, string model, int year)
        {
            Name = name;
            Price = price;
            ProductState = productState;
            VinNumber = vinNumber;
            Brand = brand;
            Model = model;
            Year = year;
        }
    }
}
