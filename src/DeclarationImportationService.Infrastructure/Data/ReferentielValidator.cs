using DeclarationImportationService.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeclarationImportationService.Infrastructure.Data;

public class ReferentielValidator : IReferentielValidator
{
    private readonly DossierDbContext _db;

    public ReferentielValidator(DossierDbContext db)
    {
        _db = db;
    }

    public async Task<bool> DepartementExistsAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        return await _db.Sets.Departments.AnyAsync(d => d.Code == code.Trim(), cancellationToken);
    }

    public async Task<bool> ModuleExistsAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        return await _db.Sets.Modules.AnyAsync(m => m.Code == code.Trim(), cancellationToken);
    }

    public async Task<bool> PaysExistsAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        return await _db.Sets.Pays.AnyAsync(p => p.Code == code.Trim(), cancellationToken);
    }
}
