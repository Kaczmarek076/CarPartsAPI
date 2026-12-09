using CarPartsAPI.Application.UseCases;
using CarPartsAPI.Application.UseCases.Auth;
using CarPartsAPI.Domain.Factories;
using Microsoft.Extensions.DependencyInjection;

namespace CarPartsAPI.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddSingleton<IPostFactory, PostFactory>();
            services.AddSingleton<IEmployeeFactory, EmployeeFactory>();

            services.AddScoped<CreatePost>();
            services.AddScoped<GetPost>();
            services.AddScoped<Login>();
            services.AddScoped<CreateEmployee>();
            
            //--------------------------------------------------------------
            // Registrerer vores nye UseCase til hentning af medarbejdere gennem Dependency Injection.
            services.AddScoped<GetEmployees>();
            
            //--------------------------------------------------------------
            // Registrerer vores UseCase til opdatering af medarbejdere.
            services.AddScoped<UpdateEmployee>();

            //--------------------------------------------------------------
            // Registrerer vores UseCase til sletning af medarbejdere.
            services.AddScoped<DeleteEmployee>();

            return services;
        }
    }
}
