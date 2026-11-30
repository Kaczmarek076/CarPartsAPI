using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsAPI.Server.Model
{
    internal class Product
    {

        string _Name { get; set; }
        double _Price { get; set; }
        ProductState _ProductState { get; set; }
        string _VinNumber { get; set; }
        string _Brand { get; set; }
        string _Model { get; set; }
        int _Year { get; set; }

        public Product(string name, double price, ProductState productState, string vinNumber, string brand, string model, int year)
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
