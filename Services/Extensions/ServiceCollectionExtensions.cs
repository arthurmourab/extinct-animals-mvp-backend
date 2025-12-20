using Data;
using Data.Repositories;
using Domain.Interfaces.Repositories;
using Domain.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.Services;

namespace Services.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Registro do DbContext com PostgreSQL
            services.AddDbContext<MyDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Registro dos repositórios
            services.AddScoped<IAnimalRepository, AnimalRepository>();

            // Registro das interfaces
            services.AddScoped<IAnimalService, AnimalService>();

            return services;
        }
    }
}
