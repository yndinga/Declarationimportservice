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
        return await _context.Sets.LignesCommandes.FindAsync(id);
    }

    public async Task<IEnumerable<LignesCommande>> GetAllAsync()
    {
        return await _context.Sets.LignesCommandes.ToListAsync();
    }

    public async Task<LignesCommande> AddAsync(LignesCommande ligne)
    {
        await _context.Sets.LignesCommandes.AddAsync(ligne);
        await _context.SaveChangesAsync();
        return ligne;
    }

    public async Task UpdateAsync(LignesCommande ligne)
    {
        _context.Entry(ligne).State = EntityState.Modified;
        await _context.SaveChangesAsync();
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
