using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;



namespace CarPartsAPI.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            
            MongoMappings.Initialize();

            services.Configure<MongoOptions>(configuration.GetSection(MongoOptions.SectionName));
            services.AddSingleton<IMongoClient>(sp =>
            {
                Console.WriteLine("Initializing MongoDB client...");
                var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
                Console.WriteLine(options.ConnectionString);
                return new MongoClient(options.ConnectionString);
            });

            services.AddSingleton<IMongoDatabase>(sp =>
            {
                Console.WriteLine("Initializing MongoDB database...");
                var mongoClient = sp.GetRequiredService<IMongoClient>();
                var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
                Console.WriteLine(options.DatabaseName);
                return mongoClient.GetDatabase(options.DatabaseName);
            });

            services.AddSingleton<IPostRepository, PostRepository>();
            services.AddSingleton<IUserRepository, UserRepository>();
            services.AddSingleton<ILoginRepository, LoginRepository>();
            services.AddSingleton<IEmployeeRepository, EmployeeRepository>();
            services.AddSingleton<IStatisticsRepository, StatisticsRepository>();

            return services;
        }
    }
}
