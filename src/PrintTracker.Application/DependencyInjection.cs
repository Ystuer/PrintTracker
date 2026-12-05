using Microsoft.Extensions.DependencyInjection;
using PrintTracker.Application.Costing;

namespace PrintTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(new ElectricitySettings(120, 0.30m));
        services.AddSingleton<ICostStrategy, FilamentOnlyCostStrategy>();
        services.AddSingleton<ICostStrategy, FilamentAndElectricityCostStrategy>();
        return services;
    }
}
