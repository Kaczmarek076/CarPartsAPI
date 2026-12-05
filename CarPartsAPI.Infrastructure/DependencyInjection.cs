using CarPartsAPI.Application.Interfaces;
using CarPartsAPI.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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
                var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<MongoOptions>>().Value;
                return new MongoClient(options.ConnectionString);
            });

            services.AddSingleton<IMongoDatabase>(sp =>
            {
                var mongoClient = sp.GetRequiredService<IMongoClient>();
                var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<MongoOptions>>().Value;
                return mongoClient.GetDatabase(options.DatabaseName);
            });

            services.AddSingleton<IPostRepository, PostRepository>();
            services.AddSingleton<IUserRepository, UserRepository>();
            services.AddSingleton<ILoginRepository, LoginRepository>();

            return services;
        }
    }
}
