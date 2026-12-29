using Microsoft.Extensions.DependencyInjection;
using PadelGo.Application.Implementations.Services;
using PadelGo.Application.Interfaces.Services;
using PadelGo.Domain.Interfaces.Repositories;

namespace PadelGo.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));
        services.AddScoped<ICourtTypeService, CourtTypeService>();

        return services;
    }
}