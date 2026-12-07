

using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;

namespace CarPartsAPI.Domain.Factories
{
    public interface IPostFactory
    {
        public Post CreatePost(Product product);
    }
}