using Microsoft.Extensions.DependencyInjection;
using PadelGo.Application.Implementations.Services;
using PadelGo.Application.Interfaces.Services;

namespace PadelGo.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICourtTypeService, CourtTypeService>();

        return services;
    }
}