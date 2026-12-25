using Booking.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Booking.Application.Abstractions;
using Booking.Infrastructure.Repositories;
using Booking.Infrastructure.Clients;
using Booking.Application.Handlers;

namespace Booking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BookingDb");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'BookingDb' is missing or empty.");
        }

        services.AddSingleton(new SqlConnectionFactory(connectionString));
        services.AddScoped<IBookingRepository, BookingRepository>();
        
        var hotelsBaseUrl = configuration["HotelsApi:BaseUrl"];

        if (string.IsNullOrWhiteSpace(hotelsBaseUrl))
        {
            throw new InvalidOperationException(
                "HotelsApi:BaseUrl is missing or empty.");
        }

        services.AddHttpClient<IHotelsClient, HotelsClient>(httpClient =>
        {
            httpClient.BaseAddress = new Uri(hotelsBaseUrl);
            httpClient.Timeout = TimeSpan.FromSeconds(10);
        });
        
        services.AddScoped<CreateDraftBookingHandler>();

        return services;
    }
}