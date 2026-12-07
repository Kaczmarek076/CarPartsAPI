using CarPartsAPI.Domain.Enums;


namespace CarPartsAPI.Domain.Entities
{
    public class Product
    {
        public string _VinNumber { get; set; }
        public string _Name { get; set; }
        public decimal _Price { get; set; }
        public ProductState _ProductState { get; set; }
        public string _Brand { get; set; }
        public string _Model { get; set; }
        public int _Year { get; set; }

        public Product(string name, decimal price, ProductState productState, string vinNumber, string brand, string model, int year)
        {
            _Name = name;
            _Price = price;
            _ProductState = productState;
            _VinNumber = vinNumber;
            _Brand = brand;
            _Model = model;
            _Year = year;
        }
    }
}
