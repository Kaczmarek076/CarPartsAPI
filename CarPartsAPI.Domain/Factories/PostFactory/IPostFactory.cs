

using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Factories
{
    public interface IPostFactory
    {
        public Post CreatePost(string title, string productName,
            decimal price, ProductState state, string vin, string brand, string model, int year);
    }
}