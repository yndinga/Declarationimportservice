namespace DeclarationImportationService.Application.Interfaces;

public interface IDossierEtatService
{
    Task EnsureActiveEtatAsync(string codeEcran, CancellationToken cancellationToken = default);
}
