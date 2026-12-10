using CarPartsAPI.Domain.Enums;


namespace CarPartsAPI.Domain.Entities
{
    public class Product
    {
        public string VinNumber { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public ProductState ProductState { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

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
