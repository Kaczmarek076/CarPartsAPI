using System.Data;
using System.Text.Json;
using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.Factories;


namespace CarPartsAPI.Application.UseCases
{
    public class CreatePost
    {
        private readonly IPostRepository _repository;
        private readonly IPostFactory _factory;
        private readonly UpdateStatistics _updateStats;

        public CreatePost(IPostFactory factory, IPostRepository repository, UpdateStatistics updateStats)
        {
            _repository = repository;
            _factory = factory;
            _updateStats = updateStats;
        }
        public async Task Execute(ProductDTO productDto)
        {
            var post = _factory.CreatePost(
                new Product(productDto._Name, productDto._Price, productDto._ProductState, 
                productDto._VinNumber, productDto._Brand, productDto._Model, productDto._Year));

            Console.WriteLine(post.ToString());

            await _repository.AddPost(post);

            await _updateStats.Execute(post);
        }
    }
}
