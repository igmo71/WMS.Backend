using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Text;
using WMS.Backend.Application.Abstractions.Integration;
using WMS.Backend.Integration.OneSIntegration;
using Dto = WMS.Shared.Models;

namespace WMS.Backend.Integration
{
    public static class IntegrationConfiguration
    {
        public static IServiceCollection AddAppIntegration(this IServiceCollection services, IConfiguration configuration)
        {
            var oneSConfig = configuration.GetSection(IntegrationSettings.Section).Get<IntegrationSettings>()?.OneSConfig
                ?? throw new InvalidOperationException("Integration Settings Not Found");

            var authenticationString = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{oneSConfig.UserName}:{oneSConfig.Password}"));

            services.AddHttpClient<OneSClient>(httpClient =>
            {
                httpClient.BaseAddress = new Uri(oneSConfig.BaseAddress);
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authenticationString);
            });

            // Catalogs
            services.AddScoped<IIntegrationService<Dto.Catalogs.Product>, OneSIntegrationService<Dto.Catalogs.Product>>();
            services.AddScoped<IIntegrationService<Dto.Catalogs.StorageLocation>, OneSIntegrationService<Dto.Catalogs.StorageLocation>>();
            services.AddScoped<IIntegrationService<Dto.Catalogs.StorageLocationType>, OneSIntegrationService<Dto.Catalogs.StorageLocationType>>();
            services.AddScoped<IIntegrationService<Dto.Catalogs.Warehouse>, OneSIntegrationService<Dto.Catalogs.Warehouse>>();
            services.AddScoped<IIntegrationService<Dto.Catalogs.Zone>, OneSIntegrationService<Dto.Catalogs.Zone>>();

            // Documents
            services.AddScoped<IIntegrationService<Dto.Documents.OrderIn>, OneSIntegrationService<Dto.Documents.OrderIn>>();
            services.AddScoped<IIntegrationService<Dto.Documents.OrderOut>, OneSIntegrationService<Dto.Documents.OrderOut>>();
            return services;
        }
    }
}
