namespace DeclarationImportationService.Domain.Interfaces; 
using DeclarationImportationService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITransaction : IDisposable
{
    Task CommitAsync();
    Task RollbackAsync();
}

public interface ICommandeRepository
{
    Task<Commande> GetByIdAsync(Guid id);
    Task<Commande?> GetByIdNoTrackingAsync(Guid id);
    Task<Commande> GetByIdWithDetailsAsync(Guid id);
    Task<IEnumerable<Commande>> GetAllAsync();
    Task<Commande> AddAsync(Commande commande);
    Task<ITransaction> BeginTransactionAsync();
    /// <summary>
    /// Exécute une opération dans une transaction, en utilisant la stratégie d'exécution (retry).
    /// À utiliser lorsque EnableRetryOnFailure est activé sur SQL Server.
    /// </summary>
    Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action);
    Task UpdateAsync(Commande commande);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Commande>> GetByDossierIdAsync(Guid dossierId);
    Task<Commande> GetByNoCommandeAsync(string noCommande);
    Task<Commande> GetByDossierAsync(Guid dossierId);
    Task<LignesCommande> GetLigneCommandeByIdAsync(Guid id);
    Task<LignesCommande?> GetLigneCommandeByIdNoTrackingAsync(Guid id);
    Task<LignesCommande> AddLigneCommandeAsync(LignesCommande ligneCommande);
    Task UpdateLigneCommandeAsync(LignesCommande ligneCommande);
    Task DeleteLigneCommandeAsync(Guid id);
    Task RecalculateCommandeTotalsAsync(Guid commandeId);
    Task ApplySubmissionCalculationsAsync(Guid dossierId);
    Task SaveChangesAsync();

    // Méthodes pour les types de transport
    Task AddMaritimeAsync(Maritime maritime);
    Task AddAerienAsync(Aerien aerien);
    Task AddRoutierAsync(Routier routier);
    Task AddFluvialAsync(Fluvial fluvial);

    // Méthodes de mise à jour pour les types de transport
    Task UpdateMaritimeAsync(Maritime maritime);
    Task UpdateAerienAsync(Aerien aerien);
    Task UpdateRoutierAsync(Routier routier);
    Task UpdateFluvialAsync(Fluvial fluvial);

    // Méthodes pour les lignes de commande
    Task<IEnumerable<LignesCommande>> GetAllLignesCommandesAsync();
}
