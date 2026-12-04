using System;
using System.Collections.Generic;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CarPartsAPI.Server.Model
{
    internal class Product
    {
        [BsonId]
        [BsonElement("vinNumber")]
       public string _VinNumber { get; set; }

        [BsonElement("productName")]
        public string _Name { get; set; }

        [BsonElement("productPrice")]
        //[BsonRepresentation(BsonType.Decimal128)]  // mongodb version af decimal
        public decimal _Price { get; set; }

        [BsonElement("productState")]
        public ProductState _ProductState { get; set; }

        [BsonElement("brand")]
        public string _Brand { get; set; }

        [BsonElement("model")]
        public string _Model { get; set; }

        [BsonElement("year")]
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

        public override string ToString()
        {
            return $"Name: {_Name}, Price: {_Price}, State: {_ProductState}, VIN: {_VinNumber}, Brand: {_Brand}, Model: {_Model}, Year: {_Year}";
        }
    }
}
