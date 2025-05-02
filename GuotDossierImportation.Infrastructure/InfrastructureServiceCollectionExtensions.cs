namespace GuotDossierImportation.Infrastructure;

using GuotDossierImportation.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<DossierDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IDatabaseMigrator, DatabaseMigrator>();
        services.AddHostedService<DatabaseMigrationHostedService>();

        return services;
    }
}
