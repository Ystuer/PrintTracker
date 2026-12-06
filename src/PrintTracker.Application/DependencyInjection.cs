using Microsoft.Extensions.DependencyInjection;
using PrintTracker.Application.Abstractions.Events;
using PrintTracker.Application.Costing;
using PrintTracker.Application.Filaments.EventHandlers;
using PrintTracker.Application.PrintJobs;
using PrintTracker.Domain.Events;

namespace PrintTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(new ElectricitySettings(120, 0.30m));
        services.AddSingleton<ICostStrategy, FilamentOnlyCostStrategy>();
        services.AddSingleton<ICostStrategy, FilamentAndElectricityCostStrategy>();
        services.AddScoped<IPrintJobService, PrintJobService>();
        services.AddScoped<IDomainEventHandler<FilamentRanLowEvent>, LogLowFilamentHandler>();
        return services;
    }
}
