namespace DeclarationImportationService.Infrastructure.Repositories;

using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Infrastructure.Data;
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
        return await _context.Sets.Routiers.ToListAsync();
    }

    public async Task<Routier> GetById(Guid id)
    {
        return await _context.Sets.Routiers.FindAsync(id);
    }

    public async Task<Routier> Add(Routier routier)
    {
        await _context.Sets.Routiers.AddAsync(routier);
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
        var routier = await _context.Sets.Routiers.FindAsync(id);
        if (routier != null)
        {
            _context.Sets.Routiers.Remove(routier);
            await _context.SaveChangesAsync();
        }
    }
}
