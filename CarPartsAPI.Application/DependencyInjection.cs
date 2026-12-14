using CarPartsAPI.Application.UseCases;
using CarPartsAPI.Application.UseCases.Auth;
using CarPartsAPI.Domain.Factories;
using Microsoft.Extensions.DependencyInjection;

namespace CarPartsAPI.Application
{
    /// <summary>
    /// Registers the application layer's factories and use cases with the dependency injection container.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Adds the application layer's services to the service collection.
        /// </summary>
        /// <param name="services">The service collection to register the services with.</param>
        /// <returns>The same service collection, to allow call chaining.</returns>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddSingleton<IPostFactory, PostFactory>();
            services.AddSingleton<IEmployeeFactory, EmployeeFactory>();

            services.AddScoped<CreatePost>();
            services.AddScoped<GetPost>();

            services.AddScoped<Login>();
            services.AddScoped<CreateEmployee>();
            services.AddScoped<GetEmployees>();
            services.AddScoped<UpdateEmployee>();
            services.AddScoped<DeleteEmployee>();

            services.AddScoped<GetStatistics>();
            services.AddScoped<UpdateStatistics>();

            return services;
        }
    }
}
