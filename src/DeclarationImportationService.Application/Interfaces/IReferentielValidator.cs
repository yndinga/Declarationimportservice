namespace DeclarationImportationService.Application.Interfaces;

/// <summary>Vérifie qu'un code existe dans les tables référentiel (évite les violations FK à l'insertion).</summary>
public interface IReferentielValidator
{
    Task<bool> DepartementExistsAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> ModuleExistsAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> PaysExistsAsync(string code, CancellationToken cancellationToken = default);
}
