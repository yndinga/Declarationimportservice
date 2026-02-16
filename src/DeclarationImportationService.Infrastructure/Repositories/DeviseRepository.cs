namespace DeclarationImportationService.Infrastructure.Repositories;

using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class DeviseRepository : IDeviseRepository
{
    private readonly DossierDbContext _context;

    public DeviseRepository(DossierDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        return await _context.Sets.Devises
            .AnyAsync(d => d.Code == code);
    }
}
