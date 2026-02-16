namespace DeclarationImportationService.Infrastructure;

using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Infrastructure.Data;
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
            var tables = await _context.Database
                .SqlQueryRaw<string>("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'")
                .ToListAsync(cancellationToken);
            Console.WriteLine($"Tables existantes : {string.Join(", ", tables)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la migration : {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Détails de l'erreur : {ex.InnerException.Message}");
            }
            // Message explicite si le fichier .mdf existe déjà (base détachée ou fichiers orphelins)
            var fullMessage = ex.InnerException?.Message ?? ex.Message;
            if (fullMessage.Contains("already exists", StringComparison.OrdinalIgnoreCase) && fullMessage.Contains(".mdf", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(">>> Conseil : La base MS_DECLARATION n'existe plus dans SQL Server mais les fichiers .mdf/.ldf sont encore sur le disque. Soit attacher la base (ATTACH), soit supprimer les fichiers orphelins dans le dossier data SQL Server, puis redémarrer l'application.");
            }
            throw;
        }
    }
}