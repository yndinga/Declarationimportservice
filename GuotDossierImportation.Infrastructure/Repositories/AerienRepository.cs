namespace GuotDossierImportation.Infrastructure.Repositories;

using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    public class AerienRepository : IAerienRepository
{
    private readonly DossierDbContext _context;
    public AerienRepository(DossierDbContext context)
    {
        _context = context;
    }
    public async Task<Aerien> GetByIdAsync(Guid id)
    {
        return await _context.Aeriens.FindAsync(id);
    }
    public async Task<IEnumerable<Aerien>> GetAllAsync()
    {
        return await _context.Aeriens.ToListAsync();
    }
    public async Task<Aerien> AddAsync(Aerien aerien)
    {
        await _context.Aeriens.AddAsync(aerien);
        await _context.SaveChangesAsync();
        return aerien;
    }
    public async Task UpdateAsync(Aerien aerien)
    {
        _context.Entry(aerien).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(Guid id)
    {
        var aerien = await _context.Aeriens.FindAsync(id);
        if (aerien != null)
        {
            _context.Aeriens.Remove(aerien);
            await _context.SaveChangesAsync();
        }
    }
    public Task<Aerien> GetLastTransportAsync()
    {
        throw new NotImplementedException();
    }
}
   

