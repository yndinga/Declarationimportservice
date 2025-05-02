namespace GuotDossierImportation.Infrastructure; 
using GuotDossierImportation.Application.Interfaces;
using GuotDossierImportation.Application.Services;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Infrastructure.Repositories;
using GuotDossierImportation.Utilities;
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

        services.AddDbContext<Data.DossierDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DossierConnect")));
        Debug.WriteLine("DbContext registered.");
        Console.WriteLine("DbContext registered.");

        services.AddScoped<IDossierRepository, DossierRepository>();
        services.AddScoped<IDossierService, DossierService>();
        services.AddScoped<ICommandeRepository, CommandeRepository>();
        services.AddScoped<ICommandeService, CommandeService>();
        services.AddScoped<ILigneRepository, LigneRepository>();
        services.AddScoped<ILigneService, LigneService>();
        services.AddScoped<DossierNumberGenerator>();
        Debug.WriteLine("Repositories and Services registered.");
        Console.WriteLine("Repositories and Services registered.");

        // Enregistrement du Migrator
        Debug.WriteLine("Registering IDatabaseMigrator...");
        Console.WriteLine("Registering IDatabaseMigrator...");
        services.AddScoped<IDatabaseMigrator, DatabaseMigrator>();
        Debug.WriteLine("IDatabaseMigrator registered.");
        Console.WriteLine("IDatabaseMigrator registered.");

        Debug.WriteLine("Exiting AddInfrastructure.");
        Console.WriteLine("Exiting AddInfrastructure.");
        return services;
    }
}
