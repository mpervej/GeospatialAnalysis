using GeospatialAnalysis.Application.Interfaces;
using GeospatialAnalysis.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GeospatialAnalysis.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IRegionService, RegionService>();
        return services;
    }
}
