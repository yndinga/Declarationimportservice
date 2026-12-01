using DeclarationImportationService.Domain.Models;

namespace DeclarationImportationService.Application.Interfaces;

public interface IVisaDossierSagaService
{
    Task RouteDossierVersVisasAsync(Dossier dossier, CancellationToken cancellationToken = default);
}
