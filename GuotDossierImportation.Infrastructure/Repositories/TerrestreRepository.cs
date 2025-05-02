namespace GuotDossierImportation.Infrastructure.Repositories;

using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class RoutierRepository : IRoutierRepository
{
    private readonly DossierDbContext _context;

    public RoutierRepository(DossierDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Routier>> GetAll()
    {
        return await _context.Routiers.ToListAsync();
    }

    public async Task<Routier> GetById(Guid id)
    {
        return await _context.Routiers.FindAsync(id);
    }

    public async Task<Routier> Add(Routier routier)
    {
        await _context.Routiers.AddAsync(routier);
        await _context.SaveChangesAsync();
        return routier;
    }

    public async Task<Routier> Update(Routier routier)
    {
        _context.Entry(routier).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return routier;
    }

    public async Task Delete(Guid id)
    {
        var routier = await _context.Routiers.FindAsync(id);
        if (routier != null)
        {
            _context.Routiers.Remove(routier);
            await _context.SaveChangesAsync();
        }
    }
}
