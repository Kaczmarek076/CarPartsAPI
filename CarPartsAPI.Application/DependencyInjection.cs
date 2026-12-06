using CarPartsAPI.Application.UseCases;
using CarPartsAPI.Domain.Factories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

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

            return services;
        }
    }
}
