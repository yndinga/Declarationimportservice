namespace DeclarationImportationService.Infrastructure.Repositories;

using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class IncotermRepository : IIncotermRepository
{
    private readonly DossierDbContext _context;

    public IncotermRepository(DossierDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        return await _context.Sets.Incoterms
            .AnyAsync(i => i.Code == code);
    }
}
