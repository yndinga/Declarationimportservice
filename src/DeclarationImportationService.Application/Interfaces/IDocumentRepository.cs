namespace DeclarationImportationService.Application.Interfaces;

using DeclarationImportationService.Domain.Models;

public interface IDocumentRepository
{
    Task<Document> AddAsync(Document document, CancellationToken cancellationToken = default);
    Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Document>> GetByDossierIdAsync(Guid dossierId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByDossierIdAsync(Guid dossierId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
