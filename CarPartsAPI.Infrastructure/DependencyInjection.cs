using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CarPartsAPI.Infrastructure
{
    /// <summary>
    /// Registers the infrastructure layer's MongoDB connection and repositories with the dependency injection container.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Adds the MongoDB client, database, and repositories to the service collection.
        /// </summary>
        /// <param name="services">The service collection to register the services with.</param>
        /// <param name="configuration">
        /// The application configuration, which must contain a "Mongo" section
        /// with a connection string and a database name.
        /// </param>
        /// <returns>The same service collection, to allow call chaining.</returns>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            MongoMappings.Initialize();

            services.Configure<MongoOptions>(configuration.GetSection(MongoOptions.SectionName));

            services.AddSingleton<IMongoClient>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
                return new MongoClient(options.ConnectionString);
            });

            services.AddSingleton<IMongoDatabase>(sp =>
            {
                var mongoClient = sp.GetRequiredService<IMongoClient>();
                var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
                return mongoClient.GetDatabase(options.DatabaseName);
            });

            services.AddSingleton<IPostRepository, PostRepository>();
            services.AddSingleton<IEmployeeRepository, EmployeeRepository>();
            services.AddSingleton<ILoginRepository, LoginRepository>();
            services.AddSingleton<IStatisticsRepository, StatisticsRepository>();
            services.AddSingleton<IUserRepository, UserRepository>();

            return services;
        }
    }
}