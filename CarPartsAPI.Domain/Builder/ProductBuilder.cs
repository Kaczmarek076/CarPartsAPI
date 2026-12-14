using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Builder
{
    /// <summary>
    /// Builds <see cref="Product"/> instances using a fluent interface.
    /// </summary>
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


        /// <summary>
        /// Creates a new, empty product builder.
        /// </summary>
        /// <returns>A new <see cref="ProductBuilder"/>.</returns>
        public static ProductBuilder Create()
        {
            return new ProductBuilder();
        }



        /// <summary>
        /// Sets the product name.
        /// </summary>
        /// <param name="name">The name of the product.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public ProductBuilder WithName(string name)
        {
            _name = name;
            return this;
        }



        /// <summary>
        /// Sets the product price.
        /// </summary>
        /// <param name="price">The price of the product.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public ProductBuilder WithPrice(decimal price)
        {
            _price = price;
            return this;
        }



        /// <summary>
        /// Sets the product's condition.
        /// </summary>
        /// <param name="state">The condition of the product.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public ProductBuilder WithState(ProductState state)
        {
            _state = state;
            return this;
        }



        /// <summary>
        /// Sets the vehicle identification number (VIN).
        /// </summary>
        /// <param name="vin">The VIN of the vehicle the product belongs to or comes from.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public ProductBuilder WithVin(string vin)
        {
            _vin = vin;
            return this;
        }



        /// <summary>
        /// Sets the vehicle brand.
        /// </summary>
        /// <param name="brand">The brand of the vehicle.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public ProductBuilder WithBrand(string brand)
        {
            _brand = brand;
            return this;
        }



        /// <summary>
        /// Sets the vehicle model.
        /// </summary>
        /// <param name="model">The model of the vehicle.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public ProductBuilder WithModel(string model)
        {
            _model = model;
            return this;
        }



        /// <summary>
        /// Sets the vehicle's model year.
        /// </summary>
        /// <param name="year">The model year of the vehicle.</param>
        /// <returns>The same builder, to allow call chaining.</returns>
        public ProductBuilder WithYear(int year)
        {
            _year = year;
            return this;
        }



        /// <summary>
        /// Creates a <see cref="Product"/> from the values set so far.
        /// </summary>
        /// <returns>A new <see cref="Product"/>.</returns>
        public Product Build()
        {
            return new Product(_name, _price, _state, _vin, _brand, _model, _year);
        }
    }
}