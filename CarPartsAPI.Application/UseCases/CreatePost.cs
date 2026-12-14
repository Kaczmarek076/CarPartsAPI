using System.Data;
using System.Text.Json;
using CarPartsAPI.Application.DTOs;
using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Domain.Entities;
using CarPartsAPI.Domain.Enums;
using CarPartsAPI.Domain.Factories;


namespace CarPartsAPI.Application.UseCases
{
    /// <summary>
    /// Creates a post from product data, persists it, and updates yearly statistics.
    /// </summary>
    public class CreatePost
    {
        private readonly IPostRepository _repository;
        private readonly IPostFactory _factory;
        private readonly UpdateStatistics _updateStats;


        /// <summary>
        /// Initializes the create-post use case.
        /// </summary>
        /// <param name="factory">The factory used to create the post.</param>
        /// <param name="repository">The repository used to persist the post.</param>
        /// <param name="updateStats">The use case used to update statistics after a post is saved.</param>
        public CreatePost(IPostFactory factory, IPostRepository repository, UpdateStatistics updateStats)
        {
            _repository = repository;
            _factory = factory;
            _updateStats = updateStats;
        }



        /// <summary>
        /// Creates a post from the given product data, saves it, then updates statistics.
        /// </summary>
        /// <param name="productDto">The product data included in the post.</param>
        /// <returns>A task that completes once the post is saved and statistics are updated.</returns>
        public async Task Execute(ProductDTO productDto)
        {
            var post = _factory.CreatePost(
                new Product(productDto._Name, productDto._Price, productDto._ProductState,
                productDto._VinNumber, productDto._Brand, productDto._Model, productDto._Year));

            // Statistics are updated only after the post is saved, so failed saves aren't counted.
            await _repository.AddPost(post);
            await _updateStats.Execute(post);
        }
    }
}
