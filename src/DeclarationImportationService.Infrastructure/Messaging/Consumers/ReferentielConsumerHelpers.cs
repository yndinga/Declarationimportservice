using DeclarationImportationService.Application.Interfaces;

namespace DeclarationImportationService.Infrastructure.Messaging.Consumers;

internal static class ReferentielConsumerHelpers
{
    public static Task Insert<TLocal>(
        IReferentielSyncService sync,
        Guid id,
        string payloadJson,
        CancellationToken ct)
        where TLocal : class =>
        sync.InsertFromJsonAsync<TLocal>(id, payloadJson, ct);

    public static Task Upsert<TLocal>(
        IReferentielSyncService sync,
        Guid id,
        string payloadJson,
        CancellationToken ct)
        where TLocal : class =>
        sync.UpsertFromJsonAsync<TLocal>(id, payloadJson, ct);

    public static Task Delete<TLocal>(
        IReferentielSyncService sync,
        Guid id,
        CancellationToken ct)
        where TLocal : class =>
        sync.DeleteAsync<TLocal>(id, ct);
}
