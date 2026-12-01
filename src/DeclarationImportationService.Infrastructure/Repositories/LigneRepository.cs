namespace DeclarationImportationService.Infrastructure.Repositories; 
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class LigneRepository : ILigneRepository
{
    private readonly DossierDbContext _context;

    public LigneRepository(DossierDbContext context)
    {
        _context = context;
    }

    public async Task<LignesCommande> GetByIdAsync(Guid id)
    {
        return await _context.Sets.LignesCommandes
            .AsNoTracking()
            .FirstOrDefaultAsync(ligne => ligne.ID == id);
    }

    public async Task<IEnumerable<LignesCommande>> GetAllAsync()
    {
        return await _context.Sets.LignesCommandes
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<LignesCommande> AddAsync(LignesCommande ligne)
    {
        await _context.Sets.LignesCommandes.AddAsync(ligne);
        await _context.SaveChangesAsync();
        return ligne;
    }

    public async Task UpdateAsync(LignesCommande ligne)
    {
        await _context.Sets.LignesCommandes
            .Where(item => item.ID == ligne.ID)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.CommandeId, ligne.CommandeId)
                .SetProperty(item => item.NoLigne, ligne.NoLigne)
                .SetProperty(item => item.PositionTarifaire, ligne.PositionTarifaire)
                .SetProperty(item => item.Designation, ligne.Designation)
                .SetProperty(item => item.Marque, ligne.Marque)
                .SetProperty(item => item.Colisage, ligne.Colisage)
                .SetProperty(item => item.MasseBrute, ligne.MasseBrute)
                .SetProperty(item => item.MasseNette, ligne.MasseNette)
                .SetProperty(item => item.Volume, ligne.Volume)
                .SetProperty(item => item.Quantite, ligne.Quantite)
                .SetProperty(item => item.PrixUnitaire, ligne.PrixUnitaire)
                .SetProperty(item => item.ValeurDevise, ligne.ValeurDevise)
                .SetProperty(item => item.ValeurFCFA, ligne.ValeurFCFA)
                .SetProperty(item => item.UniteStatistique, ligne.UniteStatistique)
                .SetProperty(item => item.PaysOrigine, ligne.PaysOrigine)
                .SetProperty(item => item.ModifierLe, ligne.ModifierLe)
                .SetProperty(item => item.ModifierPar, ligne.ModifierPar));
    }

    public async Task DeleteAsync(Guid id)
    {
        var ligne = await _context.Sets.LignesCommandes.FindAsync(id);
        if (ligne != null)
        {
            _context.Sets.LignesCommandes.Remove(ligne);
            await _context.SaveChangesAsync();
        }
    }
}
