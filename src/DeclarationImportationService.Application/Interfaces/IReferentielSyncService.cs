namespace DeclarationImportationService.Application.Interfaces;

public interface IReferentielSyncService
{
    /// <summary>Created : insère uniquement si absent (idempotent sur rejeu).</summary>
    Task InsertFromJsonAsync<TEntity>(Guid id, string payloadJson, CancellationToken ct = default)
        where TEntity : class;

    /// <summary>Updated : met à jour ou insère si absent (upsert).</summary>
    Task UpsertFromJsonAsync<TEntity>(Guid id, string payloadJson, CancellationToken ct = default)
        where TEntity : class;

    Task DeleteAsync<TEntity>(Guid id, CancellationToken ct = default)
        where TEntity : class;

    Task InsertPaysAsync(Guid id, string code, string nom, bool actif, CancellationToken ct = default);

    Task UpsertPaysAsync(Guid id, string code, string nom, bool actif, CancellationToken ct = default);

    Task DeletePaysAsync(Guid id, CancellationToken ct = default);

    Task UpsertPaysFromJsonAsync(Guid id, string payloadJson, CancellationToken ct = default);
}
