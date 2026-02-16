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
public class FluvialRepository : IFluvialRepository
{
    private readonly DossierDbContext _context;
    public FluvialRepository(DossierDbContext context)
    {
        _context = context;
    }
    public async Task<Fluvial> GetByIdAsync(Guid id)
    {
        return await _context.Sets.Fluvials.FindAsync(id);
    }
    public async Task<IEnumerable<Fluvial>> GetAllAsync()
    {
        return await _context.Sets.Fluvials.ToListAsync();
    }
    public async Task<Fluvial> AddAsync(Fluvial fluvial)
    {
        await _context.Sets.Fluvials.AddAsync(fluvial);
        await _context.SaveChangesAsync();
        return fluvial;
    }
    public async Task UpdateAsync(Fluvial fluvial)
    {
        _context.Entry(fluvial).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(Guid id)
    {
        var fluvial = await _context.Sets.Fluvials.FindAsync(id);
        if (fluvial != null)
        {
            _context.Sets.Fluvials.Remove(fluvial);
            await _context.SaveChangesAsync();
        }
    }
    public Task<Fluvial> GetLastTransportAsync()
    {
        throw new NotImplementedException();
    }
}

