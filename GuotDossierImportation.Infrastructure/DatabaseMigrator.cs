namespace GuotDossierImportation.Infrastructure;

using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;

public class DatabaseMigrator : IDatabaseMigrator
{
    private readonly DossierDbContext _context;

    public DatabaseMigrator(DossierDbContext context)
    {
        _context = context;
    }

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            Console.WriteLine("Début de la migration de la base de données...");
            
            // Vérifier si la base de données existe
            Console.WriteLine("Vérification de l'existence de la base de données...");
            var dbExists = await _context.Database.CanConnectAsync(cancellationToken);
            Console.WriteLine($"Base de données existante : {dbExists}");

            // Obtenir les migrations en attente
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync(cancellationToken);
            Console.WriteLine($"Migrations en attente : {string.Join(", ", pendingMigrations)}");

            // Appliquer les migrations
            Console.WriteLine("Application des migrations...");
            await _context.Database.MigrateAsync(cancellationToken);
            Console.WriteLine("Migrations appliquées avec succès");

            // Vérifier les tables
            var tables = await _context.Database.SqlQueryRaw<string>(
                "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'").ToListAsync(cancellationToken);
            Console.WriteLine($"Tables existantes : {string.Join(", ", tables)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la migration : {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Détails de l'erreur : {ex.InnerException.Message}");
            }
            throw;
        }
    }
}