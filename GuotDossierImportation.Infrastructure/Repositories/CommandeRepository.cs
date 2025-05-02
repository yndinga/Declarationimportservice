namespace GuotDossierImportation.Infrastructure.Repositories; 
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Infrastructure.Data;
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
            .Include(c => c.LignesCommandes)
            .Include(c => c.Maritime)
            .Include(c => c.Aerien)
            .Include(c => c.Routier)
            .Include(c => c.Fluvial)
            .AsSplitQuery();
    }

    public async Task<Commande> GetByIdAsync(Guid id)
    {
        return await IncludeAllTransports(_context.Commandes)
            .FirstOrDefaultAsync(c => c.ID == id);
    }

    public async Task<IEnumerable<Commande>> GetAllAsync()
    {
        return await IncludeAllTransports(_context.Commandes)
            .ToListAsync();
    }

    public async Task<Commande> AddAsync(Commande commande)
    {
        await _context.Commandes.AddAsync(commande);
        await _context.SaveChangesAsync();
        return await GetByIdAsync(commande.ID);
    }

    public async Task<ITransaction> BeginTransactionAsync()
    {
        var transaction = await _context.Database.BeginTransactionAsync();
        return new EfTransaction(transaction);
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
        var commande = await _context.Commandes.FindAsync(id);
        if (commande != null)
        {
            _context.Commandes.Remove(commande);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Commande> GetByIdWithDetailsAsync(Guid id)
    {
        Console.WriteLine($"Chargement de la commande avec l'ID : {id}");
        var commande = await IncludeAllTransports(_context.Commandes)
            .FirstOrDefaultAsync(c => c.ID == id);

        if (commande != null)
        {
            Console.WriteLine($"Commande trouvée. Vérification des relations :");
            Console.WriteLine($"- LignesCommandes : {commande.LignesCommandes?.Count ?? 0} lignes");
            
            if (commande.Maritime != null)
            {
                Console.WriteLine($"- Maritime : chargé");
                Console.WriteLine($"  - PortEmbarquement : {commande.Maritime.PortEmbarquement}");
                Console.WriteLine($"  - PortDebarquement : {commande.Maritime.PortDebarquement}");
            }
            else
            {
                Console.WriteLine("- Maritime : non chargé");
            }

            if (commande.Aerien != null)
            {
                Console.WriteLine($"- Aérien : chargé");
                Console.WriteLine($"  - AeroportEmbarquement : {commande.Aerien.AeroportEmbarquement}");
                Console.WriteLine($"  - AeroportDebarquement : {commande.Aerien.AeroportDebarquement}");
            }
            else
            {
                Console.WriteLine("- Aérien : non chargé");
            }

            if (commande.Routier != null)
            {
                Console.WriteLine($"- Routier : chargé");
                Console.WriteLine($"  - RouteNationale : {commande.Routier.RouteNationale}");
            }
            else
            {
                Console.WriteLine("- Routier : non chargé");
            }

            if (commande.Fluvial != null)
            {
                Console.WriteLine($"- Fluvial : chargé");
                Console.WriteLine($"  - FleuveEmbarquement : {commande.Fluvial.FleuveEmbarquement}");
                Console.WriteLine($"  - FleuveDebarquement : {commande.Fluvial.FleuveDebarquement}");
            }
            else
            {
                Console.WriteLine("- Fluvial : non chargé");
            }
        }
        else
        {
            Console.WriteLine($"Aucune commande trouvée avec l'ID : {id}");
        }

        return commande;
    }

    public async Task<IEnumerable<Commande>> GetByDossierIdAsync(Guid dossierId)
    {
        return await IncludeAllTransports(_context.Commandes)
            .Where(c => c.DossierId == dossierId)
            .ToListAsync();
    }

    public async Task<Commande> GetByNoCommandeAsync(string noCommande)
    {
        return await _context.Commandes
            .Include(c => c.LignesCommandes)
            .FirstOrDefaultAsync(c => c.NoFacture == noCommande);
    }

    public async Task AddMaritimeAsync(Maritime maritime)
    {
        Console.WriteLine($"Ajout maritime - CommandeId: {maritime.CommandeId}, Ports: {maritime.PortEmbarquement} -> {maritime.PortDebarquement}");
        await _context.Maritimes.AddAsync(maritime);
    }

    public async Task AddAerienAsync(Aerien aerien)
    {
        Console.WriteLine($"Ajout aérien - CommandeId: {aerien.CommandeId}, Aéroports: {aerien.AeroportEmbarquement} -> {aerien.AeroportDebarquement}");
        await _context.Aeriens.AddAsync(aerien);
    }

    public async Task AddRoutierAsync(Routier routier)
    {
        Console.WriteLine($"Ajout routier - CommandeId: {routier.CommandeId}, Route: {routier.RouteNationale}");
        await _context.Routiers.AddAsync(routier);
    }

    public async Task AddFluvialAsync(Fluvial fluvial)
    {
        Console.WriteLine($"Ajout fluvial - CommandeId: {fluvial.CommandeId}, Fleuves: {fluvial.FleuveEmbarquement} -> {fluvial.FleuveDebarquement}");
        await _context.Fluvials.AddAsync(fluvial);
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
        return await _context.LignesCommandes.FindAsync(id);
    }

    public async Task<LignesCommande> AddLigneCommandeAsync(LignesCommande ligneCommande)
    {
        await _context.LignesCommandes.AddAsync(ligneCommande);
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
        var ligneCommande = await _context.LignesCommandes.FindAsync(id);
        if (ligneCommande != null)
        {
            _context.LignesCommandes.Remove(ligneCommande);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteTransportAsync(Guid commandeId)
    {
        var maritime = await _context.Maritimes.FirstOrDefaultAsync(m => m.CommandeId == commandeId);
        if (maritime != null)
        {
            _context.Maritimes.Remove(maritime);
        }

        var aerien = await _context.Aeriens.FirstOrDefaultAsync(a => a.CommandeId == commandeId);
        if (aerien != null)
        {
            _context.Aeriens.Remove(aerien);
        }

        var routier = await _context.Routiers.FirstOrDefaultAsync(r => r.CommandeId == commandeId);
        if (routier != null)
        {
            _context.Routiers.Remove(routier);
        }

        var fluvial = await _context.Fluvials.FirstOrDefaultAsync(f => f.CommandeId == commandeId);
        if (fluvial != null)
        {
            _context.Fluvials.Remove(fluvial);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<LignesCommande>> GetAllLignesCommandesAsync()
    {
        return await _context.LignesCommandes.ToListAsync();
    }

    public async Task<Commande> GetByDossierAsync(Guid dossierId)
    {
        return await IncludeAllTransports(_context.Commandes)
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
