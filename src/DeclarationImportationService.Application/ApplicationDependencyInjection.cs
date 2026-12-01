using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Application.Services;

namespace DeclarationImportationService.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(_ => { }, Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
        });

        // Enregistrer le service de conversion de devises
        // TODO: Remplacer par HttpCurrencyConversionService lorsque le microservice sera disponible
        services.AddSingleton<ICurrencyConversionService, JsonCurrencyConversionService>();

        return services;
    }
} 
