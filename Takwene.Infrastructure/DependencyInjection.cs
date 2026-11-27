using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Takwene.Application.Abstractions;
using Takwene.Infrastructure.Persistence;

namespace Takwene.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTakweneInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<TakweneDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<EfRepositories>();
        services.AddScoped<IArtistRepository>(provider => provider.GetRequiredService<EfRepositories>());
        services.AddScoped<ITrackRepository>(provider => provider.GetRequiredService<EfRepositories>());
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<TakweneDbContext>());
        return services;
    }
}
