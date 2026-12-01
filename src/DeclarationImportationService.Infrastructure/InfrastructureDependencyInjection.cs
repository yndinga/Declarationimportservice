namespace DeclarationImportationService.Infrastructure;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Application.Services;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Infrastructure.Data;
using DeclarationImportationService.Infrastructure.Repositories;
using DeclarationImportationService.Infrastructure.Messaging;
using DeclarationImportationService.Infrastructure.Storage;
using DeclarationImportationService.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Log entry into the method
        Debug.WriteLine("Entering AddInfrastructure...");
        Console.WriteLine("Entering AddInfrastructure..."); // Also console for visibility

        services.AddHttpContextAccessor();
        services.AddScoped<Application.Interfaces.ICurrentUserService, Services.CurrentUserService>();

        services.AddDbContext<Data.DossierDbContext>((sp, options) =>
            options.UseSqlServer(
                configuration.GetConnectionString("DossierConnect"),
                sqlOptions => sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null)));
        Debug.WriteLine("DbContext registered.");
        Console.WriteLine("DbContext registered.");

        services.AddScoped<IDossierRepository, DossierRepository>();
        services.AddScoped<IDossierService, DossierService>();
        services.AddScoped<ICommandeRepository, CommandeRepository>();
        services.AddScoped<IDeviseRepository, DeviseRepository>();
        services.AddScoped<IIncotermRepository, IncotermRepository>();
        services.AddScoped<ICommandeService, CommandeService>();
        services.AddScoped<ICommandeCurrencyCalculationService, Services.CommandeCurrencyCalculationService>();
        services.AddScoped<IVisaDossierSagaService, Services.VisaDossierSagaService>();
        services.AddScoped<ILigneRepository, LigneRepository>();
        services.AddScoped<ILigneService, LigneService>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddSingleton<IObjectStorageService, MinioObjectStorageService>();
        services.AddScoped<DossierNumberGenerator>();
        Debug.WriteLine("Repositories and Services registered.");
        Console.WriteLine("Repositories and Services registered.");

        // Enregistrement du Migrator
        Debug.WriteLine("Registering IDatabaseMigrator...");
        Console.WriteLine("Registering IDatabaseMigrator...");
        services.AddScoped<IDatabaseMigrator, DatabaseMigrator>();
        Debug.WriteLine("IDatabaseMigrator registered.");
        Console.WriteLine("IDatabaseMigrator registered.");

        services.AddScoped<Application.Interfaces.IReferentielValidator, ReferentielValidator>();
        services.AddReferentielMessaging(configuration);

        Debug.WriteLine("Exiting AddInfrastructure.");
        Console.WriteLine("Exiting AddInfrastructure.");
        return services;
    }
}
