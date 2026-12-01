namespace DeclarationImportationService.Infrastructure.Repositories; 
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Enums;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using DeclarationImportationService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

public class DossierRepository : IDossierRepository
{
    private readonly DossierDbContext _context;

    public DossierRepository(DossierDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Dossier?> GetByIdAsync(Guid id, bool includeDetails = false)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("L'ID ne peut pas être vide", nameof(id));

        var query = _context.Sets.Dossiers.AsQueryable();

        if (includeDetails)
        {
            query = query
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.LignesCommandes)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Maritime)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Aerien)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Routier)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Fluvial)
                .AsSplitQuery();
        }

        var dossier = await query.FirstOrDefaultAsync(d => d.ID == id);

        if (dossier == null)
        {
            throw new KeyNotFoundException($"Dossier non trouvé avec l'ID : {id}");
        }

        return dossier;
    }

    public async Task<Dossier> GetByNoAsync(string noDossier, bool includeDetails = false)
    {
        if (string.IsNullOrWhiteSpace(noDossier))
            throw new ArgumentException("Le numéro de dossier ne peut pas être vide", nameof(noDossier));

        // Nettoyer le numéro de dossier pour éviter les injections
        var cleanNoDossier = noDossier.Trim().ToUpper();
        
        var query = _context.Sets.Dossiers.AsQueryable();

        if (includeDetails)
        {
            query = query
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.LignesCommandes)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Maritime)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Aerien)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Routier)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Fluvial)
                .AsSplitQuery();
        }

        var dossier = await query.FirstOrDefaultAsync(d => d.NoDossier == cleanNoDossier);

        if (dossier == null)
        {
            throw new KeyNotFoundException($"Dossier non trouvé avec le numéro : {cleanNoDossier}");
        }

        return dossier;
    }

    public async Task<IEnumerable<Dossier>> GetAllAsync(bool includeDetails = false)
    {
        var query = _context.Sets.Dossiers.AsQueryable();

        if (includeDetails)
        {
            query = query
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.LignesCommandes)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Maritime)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Aerien)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Routier)
                .Include(d => d.Commandes)
                    .ThenInclude(c => c.Fluvial)
                .AsSplitQuery();
        }

        return await query.ToListAsync();
    }

    public async Task<Dossier> AddAsync(Dossier dossier)
    {
        if (dossier == null)
        {
            throw new ArgumentNullException(nameof(dossier), "Le dossier ne peut pas être null");
        }

        await _context.Sets.Dossiers.AddAsync(dossier);
        await _context.SaveChangesAsync();
        return dossier;
    }

    public async Task UpdateAsync(Dossier dossier)
    {
        if (dossier == null)
        {
            throw new ArgumentNullException(nameof(dossier), "Le dossier ne peut pas être null");
        }

        var trackedDossier = _context.Sets.Dossiers.Local
            .FirstOrDefault(item => item.ID == dossier.ID);

        if (trackedDossier is not null && !ReferenceEquals(trackedDossier, dossier))
        {
            _context.Entry(trackedDossier).CurrentValues.SetValues(dossier);
        }
        else
        {
            _context.Entry(dossier).State = EntityState.Modified;
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var dossier = await _context.Sets.Dossiers.FindAsync(id);
        if (dossier != null)
        {
            _context.Sets.Dossiers.Remove(dossier);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<object?> GetLastTransportAsync(Guid dossierId)
    {
        var commande = await _context.Sets.Commandes
            .Include(c => c.Maritime)
            .Include(c => c.Aerien)
            .Include(c => c.Routier)
            .Include(c => c.Fluvial)
            .Where(c => c.DossierId == dossierId)
            .OrderByDescending(c => c.CreerLe)
            .FirstOrDefaultAsync();

        if (commande == null)
        {
            return null;
        }

        if (commande.Maritime != null) return commande.Maritime;
        if (commande.Aerien != null) return commande.Aerien;
        if (commande.Routier != null) return commande.Routier;
        if (commande.Fluvial != null) return commande.Fluvial;
        
        return null;
    }

    public async Task<Dossier> GetLastDossierAsync()
    {
        var dossier = await _context.Sets.Dossiers
            .Include(d => d.Commandes)
                .ThenInclude(c => c.LignesCommandes)
            .Include(d => d.Commandes)
                .ThenInclude(c => c.Maritime)
            .Include(d => d.Commandes)
                .ThenInclude(c => c.Aerien)
            .Include(d => d.Commandes)
                .ThenInclude(c => c.Routier)
            .Include(d => d.Commandes)
                .ThenInclude(c => c.Fluvial)
            .AsSplitQuery()
            .OrderByDescending(d => d.CreerLe)
            .FirstOrDefaultAsync();

        if (dossier == null)
        {
            throw new KeyNotFoundException("Aucun dossier trouvé");
        }

        return dossier;
    }

    public async Task LoadTransportsAsync(Commande commande)
    {
        await _context.Entry(commande)
            .Reference(c => c.Maritime)
            .LoadAsync();

        await _context.Entry(commande)
            .Reference(c => c.Aerien)
            .LoadAsync();

        await _context.Entry(commande)
            .Reference(c => c.Routier)
            .LoadAsync();

        await _context.Entry(commande)
            .Reference(c => c.Fluvial)
            .LoadAsync();
    }
}
