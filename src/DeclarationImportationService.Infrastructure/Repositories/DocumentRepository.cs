namespace DeclarationImportationService.Infrastructure.Repositories;

using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class DocumentRepository : IDocumentRepository
{
    private readonly DossierDbContext _db;

    public DocumentRepository(DossierDbContext db) => _db = db;

    public async Task<Document> AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        _db.Sets.Documents.Add(document);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return document;
    }

    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _db.Sets.Documents.FirstOrDefaultAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false);

    public async Task<IReadOnlyList<Document>> GetByDossierIdAsync(Guid dossierId, CancellationToken cancellationToken = default)
        => await _db.Sets.Documents
            .Where(d => d.DossierId == dossierId)
            .OrderByDescending(d => d.CreerLe)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public async Task<bool> ExistsByDossierIdAsync(Guid dossierId, CancellationToken cancellationToken = default)
        => await _db.Sets.Documents.AnyAsync(d => d.DossierId == dossierId, cancellationToken).ConfigureAwait(false);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await _db.Sets.Documents.FirstOrDefaultAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false);
        if (document == null) return false;

        _db.Sets.Documents.Remove(document);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
