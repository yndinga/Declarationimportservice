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

    public async Task<string?> ResolveDepartementCodeAsync(string value, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        var normalizedValue = value.Trim().ToUpper();
        return await _db.Sets.Departments
            .AsNoTracking()
            .Where(d => d.Actif &&
                (d.Code.ToUpper() == normalizedValue || d.Nom.ToUpper() == normalizedValue))
            .Select(d => d.Code)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PositionTarifaireReferentielInfo?> GetPositionTarifaireInfoAsync(string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;

        var normalizedCode = code.Trim();
        return await _db.Sets.PositionTarifaires
            .AsNoTracking()
            .Where(p => p.Code == normalizedCode && p.Actif)
            .Select(p => new PositionTarifaireReferentielInfo(
                p.Id,
                p.Code,
                p.Description,
                p.UniteStatistique != null ? p.UniteStatistique.Code : null,
                p.UniteStatistique != null ? p.UniteStatistique.Nom : null,
                p.CategorieId,
                p.Regime))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
