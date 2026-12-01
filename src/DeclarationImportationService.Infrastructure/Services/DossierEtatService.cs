using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeclarationImportationService.Infrastructure.Services;

public sealed class DossierEtatService(DossierDbContext db) : IDossierEtatService
{
    public async Task EnsureActiveEtatAsync(string codeEcran, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codeEcran))
        {
            throw new ArgumentException("Le code etat est requis.", nameof(codeEcran));
        }

        var exists = await db.Sets.Etats
            .AsNoTracking()
            .AnyAsync(e => e.Actif && e.CodeEcran == codeEcran, cancellationToken);

        if (!exists)
        {
            throw new InvalidOperationException(
                $"L'etat referentiel '{codeEcran}' est introuvable ou inactif. Verifiez la synchronisation ReferentielService.");
        }
    }
}
