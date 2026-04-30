using GeospatialAnalysis.Domain.Interfaces;
using GeospatialAnalysis.Infrastructure.Data;
using GeospatialAnalysis.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GeospatialAnalysis.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GeospatialDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql => npgsql.UseNetTopologySuite()
            )
        );

        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IRegionRepository, RegionRepository>();

        return services;
    }
}
