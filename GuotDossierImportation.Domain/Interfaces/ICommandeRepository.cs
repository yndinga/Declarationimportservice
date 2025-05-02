namespace GuotDossierImportation.Domain.Interfaces; 
using GuotDossierImportation.Domain.Models;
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
    Task<IEnumerable<Commande>> GetAllAsync();
    Task<Commande> GetByIdAsync(Guid id);
    Task<Commande> GetByIdWithDetailsAsync(Guid id);
    Task<Commande> GetByDossierAsync(Guid dossierId);
    Task<Commande> GetByNoCommandeAsync(string noCommande);
    Task<Commande> AddAsync(Commande commande);
    Task UpdateAsync(Commande commande);
    Task DeleteAsync(Guid id);
    Task<LignesCommande> GetLigneCommandeByIdAsync(Guid id);
    Task<LignesCommande> AddLigneCommandeAsync(LignesCommande ligneCommande);
    Task UpdateLigneCommandeAsync(LignesCommande ligneCommande);
    Task DeleteLigneCommandeAsync(Guid id);
    Task SaveChangesAsync();
    Task<ITransaction> BeginTransactionAsync();
    Task<IEnumerable<Commande>> GetByDossierIdAsync(Guid dossierId);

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
