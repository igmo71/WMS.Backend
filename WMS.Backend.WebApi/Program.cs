using Microsoft.Extensions.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using Serilog;
using System.Reflection;
using WMS.Backend.Application;
using WMS.Backend.Domain.Models;
using WMS.Backend.Infrastructure;
using WMS.Backend.Infrastructure.Data;
using WMS.Backend.Infrastructure.SignalRHub;
using WMS.Backend.Integration;
using WMS.Backend.WebApi.Endpoints;

namespace WMS.Backend.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AppConfiguration.ConfigureSerilog();

            using var activityListener = AppConfiguration.ConfigureSerilogTrasing();

            var appName = Assembly.GetEntryAssembly()?.GetName().Name;

            try
            {
                Log.Information("Hello, {Name}! {Application} is Starting Up...", Environment.UserName, appName);

                var builder = WebApplication.CreateBuilder(args);

                builder.Services.AddSerilog();

                builder.Services.AddAuthorization();

                builder.Services.AddIdentityApiEndpoints<AppUser>()
                    .AddEntityFrameworkStores<AppDbContext>();

                builder.Services.AddProblemDetails();
                builder.Services.AddExceptionHandler<AppExceptionHandler>();

                builder.Services.AddOpenApi();

                var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
                    ?? throw new InvalidOperationException("AllowedOrigins not found");
                builder.Services.AddCors(options =>
                {
                    options.AddDefaultPolicy(policy =>
                    {
                        policy
                            .WithOrigins(allowedOrigins)
                            .AllowAnyHeader()
                            .AllowAnyMethod()
                            .AllowCredentials();
                    });
                });

                builder.Services.AddAppInfrastructure(builder.Configuration);
                builder.Services.AddAppIntegration(builder.Configuration);
                builder.Services.AddAppServices(builder.Configuration);

                builder.Services.AddHealthChecks()
                    .AddCheck("Self", () => HealthCheckResult.Healthy($"{appName} is Healthy."));

                builder.Services.AddHttpContextAccessor();

                builder.Services.AddHttpClient();

                var app = builder.Build();

                //if (app.Environment.IsDevelopment())
                {
                    app.MapOpenApi();

                    app.MapScalarApiReference();

                    app.UseSwaggerUi(options =>
                    {
                        options.DocumentPath = "/openapi/v1.json";
                    });
                }

                app.UseExceptionHandler();

                app.UseSerilogRequestLogging();

                app.UseHttpsRedirection();

                app.UseCors();

                app.UseAuthorization();

                app.MapHealthChecks("/health");

                app.MapIdentityApi<AppUser>();

                app.MapAppEndpoints();

                app.MapAppHub(app.Configuration);

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "{Application} Terminated Unexpectedly", appName);
            }
            finally
            {
                Log.Information("{Application} is Shutting Down...", appName);
                Log.CloseAndFlush();
            }
        }
    }
}