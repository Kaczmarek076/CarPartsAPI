using System;
using System.Collections.Generic;
using System.Text;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Builder
{
    internal class ProductBuilder
    {
        private string _name;
        private decimal _price;
        private ProductState _state;
        private string _vin;
        private string _brand;
        private string _model;
        private int _year;

        private ProductBuilder() { }

        public static ProductBuilder Create()
        {
            return new ProductBuilder();
        }

        public ProductBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public ProductBuilder WithPrice(decimal price)
        {
            _price = price;
            return this;
        }

        public ProductBuilder WithState(ProductState state)
        {
            _state = state;
            return this;
        }

        public ProductBuilder WithVin(string vin)
        {
            _vin = vin;
            return this;
        }

        public ProductBuilder WithBrand(string brand)
        {
            _brand = brand;
            return this;
        }

        public ProductBuilder WithModel(string model)
        {
            _model = model;
            return this;
        }

        public ProductBuilder WithYear(int year)
        {
            _year = year;
            return this;
        }

        public Product Build()
        {
            return new Product(_name, _price, _state, _vin, _brand, _model, _year);
        }

    }
}
