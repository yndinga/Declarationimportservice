namespace DeclarationImportationService.Infrastructure.Repositories; 
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CommandeRepository : ICommandeRepository
{
    private readonly DossierDbContext _context;

    public CommandeRepository(DossierDbContext context)
    {
        _context = context;
    }

    private static IQueryable<Commande> IncludeAllTransports(IQueryable<Commande> query)
    {
        return query
            .Include(c => c.Maritime)
            .Include(c => c.Aerien)
            .Include(c => c.Routier)
            .Include(c => c.Fluvial)
            .AsSplitQuery();
    }

    private static IQueryable<Commande> IncludeLignesCommandes(IQueryable<Commande> query)
    {
        return query
            .Include(c => c.LignesCommandes)
            .AsSplitQuery();
    }

    public async Task<Commande> GetByIdAsync(Guid id)
    {
        return await IncludeAllTransports(_context.Sets.Commandes)
            .FirstOrDefaultAsync(c => c.ID == id);
    }

    public async Task<Commande> GetByIdWithDetailsAsync(Guid id)
    {
        return await IncludeAllTransports(_context.Sets.Commandes)
            .Include(c => c.LignesCommandes)
            .FirstOrDefaultAsync(c => c.ID == id);
    }

    public async Task<IEnumerable<Commande>> GetAllAsync()
    {
        return await IncludeAllTransports(_context.Sets.Commandes)
            .ToListAsync();
    }

    public async Task<Commande> AddAsync(Commande commande)
    {
        await _context.Sets.Commandes.AddAsync(commande);
        // Ne pas sauvegarder ici car nous sommes dans une transaction
        // Le SaveChanges sera appelé après l'ajout des transports
        return commande;
    }

    public async Task<ITransaction> BeginTransactionAsync()
    {
        var transaction = await _context.Database.BeginTransactionAsync();
        return new EfTransaction(transaction);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Exécute l'action dans la stratégie d'exécution (retry) sans transaction explicite,
    /// car SqlServerRetryingExecutionStrategy ne supporte pas les transactions utilisateur.
    /// L'atomicité est assurée par un seul SaveChangesAsync à la fin de l'action.
    /// </remarks>
    public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () => await action());
    }

    public async Task UpdateAsync(Commande commande)
    {
        _context.Entry(commande).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        Console.WriteLine("Sauvegarde des modifications dans la base de données...");
        var result = await _context.SaveChangesAsync();
        Console.WriteLine($"Nombre d'entités modifiées : {result}");
    }

    public async Task DeleteAsync(Guid id)
    {
        var commande = await _context.Sets.Commandes.FindAsync(id);
        if (commande != null)
        {
            _context.Sets.Commandes.Remove(commande);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Commande>> GetByDossierIdAsync(Guid dossierId)
    {
        return await IncludeAllTransports(_context.Sets.Commandes)
            .Where(c => c.DossierId == dossierId)
            .ToListAsync();
    }

    public async Task<Commande> GetByNoCommandeAsync(string noCommande)
    {
        return await IncludeAllTransports(_context.Sets.Commandes)
            .Include(c => c.LignesCommandes)
            .FirstOrDefaultAsync(c => c.NoFacture == noCommande);
    }

    public async Task AddMaritimeAsync(Maritime maritime)
    {
        Console.WriteLine($"Ajout maritime - CommandeId: {maritime.CommandeId}, Ports: {maritime.PortEmbarquement} -> {maritime.PortDebarquement}");
        await _context.Sets.Maritimes.AddAsync(maritime);
    }

    public async Task AddAerienAsync(Aerien aerien)
    {
        Console.WriteLine($"Ajout aérien - CommandeId: {aerien.CommandeId}, Aéroports: {aerien.AeroportEmbarquement} -> {aerien.AeroportDebarquement}");
        await _context.Sets.Aeriens.AddAsync(aerien);
    }

    public async Task AddRoutierAsync(Routier routier)
    {
        Console.WriteLine($"Ajout routier - CommandeId: {routier.CommandeId}, Route: {routier.RouteNationale}");
        await _context.Sets.Routiers.AddAsync(routier);
    }

    public async Task AddFluvialAsync(Fluvial fluvial)
    {
        Console.WriteLine($"Ajout fluvial - CommandeId: {fluvial.CommandeId}, Fleuves: {fluvial.FleuveEmbarquement} -> {fluvial.FleuveDebarquement}");
        await _context.Sets.Fluvials.AddAsync(fluvial);
    }

    public async Task UpdateMaritimeAsync(Maritime maritime)
    {
        _context.Entry(maritime).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAerienAsync(Aerien aerien)
    {
        _context.Entry(aerien).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task UpdateRoutierAsync(Routier routier)
    {
        _context.Entry(routier).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task UpdateFluvialAsync(Fluvial fluvial)
    {
        _context.Entry(fluvial).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task<LignesCommande> GetLigneCommandeByIdAsync(Guid id)
    {
        return await _context.Sets.LignesCommandes.FindAsync(id);
    }

    public async Task<LignesCommande> AddLigneCommandeAsync(LignesCommande ligneCommande)
    {
        await _context.Sets.LignesCommandes.AddAsync(ligneCommande);
        await _context.SaveChangesAsync();
        return ligneCommande;
    }

    public async Task UpdateLigneCommandeAsync(LignesCommande ligneCommande)
    {
        _context.Entry(ligneCommande).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteLigneCommandeAsync(Guid id)
    {
        var ligneCommande = await _context.Sets.LignesCommandes.FindAsync(id);
        if (ligneCommande != null)
        {
            _context.Sets.LignesCommandes.Remove(ligneCommande);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteTransportAsync(Guid commandeId)
    {
        var maritime = await _context.Sets.Maritimes.FirstOrDefaultAsync(m => m.CommandeId == commandeId);
        if (maritime != null)
        {
            _context.Sets.Maritimes.Remove(maritime);
        }

        var aerien = await _context.Sets.Aeriens.FirstOrDefaultAsync(a => a.CommandeId == commandeId);
        if (aerien != null)
        {
            _context.Sets.Aeriens.Remove(aerien);
        }

        var routier = await _context.Sets.Routiers.FirstOrDefaultAsync(r => r.CommandeId == commandeId);
        if (routier != null)
        {
            _context.Sets.Routiers.Remove(routier);
        }

        var fluvial = await _context.Sets.Fluvials.FirstOrDefaultAsync(f => f.CommandeId == commandeId);
        if (fluvial != null)
        {
            _context.Sets.Fluvials.Remove(fluvial);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<LignesCommande>> GetAllLignesCommandesAsync()
    {
        return await _context.Sets.LignesCommandes.ToListAsync();
    }

    public async Task<Commande> GetByDossierAsync(Guid dossierId)
    {
        return await IncludeAllTransports(_context.Sets.Commandes)
            .Include(c => c.LignesCommandes)
            .FirstOrDefaultAsync(c => c.DossierId == dossierId);
    }

    private sealed class EfTransaction : ITransaction
    {
        private readonly IDbContextTransaction _transaction;
        private bool _disposed;

        public EfTransaction(IDbContextTransaction transaction)
        {
            _transaction = transaction;
        }

        public async Task CommitAsync()
        {
            await _transaction.CommitAsync();
        }

        public async Task RollbackAsync()
        {
            await _transaction.RollbackAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _transaction.Dispose();
                }
                _disposed = true;
            }
        }

        ~EfTransaction()
        {
            Dispose(false);
        }
    }
}
