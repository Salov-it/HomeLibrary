using HomeLibrary.Domain.Repository;
using HomeLibrary.Infrastructure.Configuration;
using HomeLibrary.Infrastructure.Database;
using HomeLibrary.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;


namespace HomeLibrary.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, bool isWebForms = false)
        {
            if (isWebForms)
                services.AddScoped<IConnectionStringProvider, AppSettingsConnectionStringProvider>();
            else
                services.AddScoped<IConnectionStringProvider, ConfigurationConnectionStringProvider>();

            services.AddScoped<IBookRepository, BookRepository>();
            return services;
        }
    }
}