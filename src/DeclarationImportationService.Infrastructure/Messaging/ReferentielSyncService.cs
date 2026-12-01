using System.Text.Json;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Commons;
using DeclarationImportationService.Domain.Models.Referentiel;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace DeclarationImportationService.Infrastructure.Messaging;

public sealed class ReferentielSyncService : IReferentielSyncService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private readonly DossierDbContext _db;
    private readonly ILogger<ReferentielSyncService> _logger;

    public ReferentielSyncService(DossierDbContext db, ILogger<ReferentielSyncService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task InsertFromJsonAsync<TEntity>(Guid id, string payloadJson, CancellationToken ct = default)
        where TEntity : class
    {
        var set = _db.Set<TEntity>();
        var entity = Deserialize<TEntity>(payloadJson);
        SetEntityId(entity, id);
        NormalizeAuditFields(entity);

        if (await set.FindAsync([id], ct) is not null ||
            await FindExistingByUniqueIndexAsync(set, entity, ct) is not null)
        {
            _logger.LogDebug("Référentiel déjà présent, Created ignoré : {Entity} ({Id})", typeof(TEntity).Name, id);
            return;
        }

        set.Add(entity);
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Référentiel inséré : {Entity} ({Id})", typeof(TEntity).Name, id);
    }

    public async Task UpsertFromJsonAsync<TEntity>(Guid id, string payloadJson, CancellationToken ct = default)
        where TEntity : class
    {
        var entity = Deserialize<TEntity>(payloadJson);
        SetEntityId(entity, id);
        NormalizeAuditFields(entity);

        var set = _db.Set<TEntity>();
        var existing = await set.FindAsync([id], ct)
            ?? await FindExistingByUniqueIndexAsync(set, entity, ct);
        if (existing is null)
        {
            set.Add(entity);
            _logger.LogInformation("Référentiel inséré (upsert) : {Entity} ({Id})", typeof(TEntity).Name, id);
        }
        else
        {
            if (!HasMeaningfulChanges(existing, entity))
            {
                _logger.LogDebug("Referentiel inchange : {Entity} ({Id})", typeof(TEntity).Name, id);
                return;
            }

            ApplyMeaningfulValues(existing, entity);
            if (existing is BaseModel updated)
                updated.ModifierLe = DateTime.UtcNow;
            _logger.LogInformation("Référentiel mis à jour : {Entity} ({Id})", typeof(TEntity).Name, id);
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync<TEntity>(Guid id, CancellationToken ct = default)
        where TEntity : class
    {
        var entity = await _db.Set<TEntity>().FindAsync([id], ct);
        if (entity is null) return;

        _db.Set<TEntity>().Remove(entity);
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Référentiel supprimé : {Entity} ({Id})", typeof(TEntity).Name, id);
    }

    public async Task InsertPaysAsync(Guid id, string code, string nom, bool actif, CancellationToken ct = default)
    {
        if (await _db.Sets.Pays.FindAsync([id], ct) is not null ||
            await _db.Sets.Pays.FirstOrDefaultAsync(p => p.Code == code, ct) is not null)
        {
            _logger.LogDebug("Pays déjà présent, Created ignoré : {Code} ({Id})", code, id);
            return;
        }

        _db.Sets.Pays.Add(new Pays
        {
            Id = id,
            Code = code,
            Nom = nom,
            Actif = actif,
            CreerLe = DateTime.UtcNow,
            ModifierLe = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Pays inséré : {Code} ({Id})", code, id);
    }

    public async Task UpsertPaysAsync(Guid id, string code, string nom, bool actif, CancellationToken ct = default)
    {
        var existing = await _db.Sets.Pays.FindAsync([id], ct)
            ?? await _db.Sets.Pays.FirstOrDefaultAsync(p => p.Code == code, ct);
        if (existing is null)
        {
            _db.Sets.Pays.Add(new Pays
            {
                Id = id,
                Code = code,
                Nom = nom,
                Actif = actif,
                CreerLe = DateTime.UtcNow,
                ModifierLe = DateTime.UtcNow
            });
            _logger.LogInformation("Pays inséré (upsert) : {Code} ({Id})", code, id);
        }
        else
        {
            if (existing.Code == code && existing.Nom == nom && existing.Actif == actif)
            {
                _logger.LogDebug("Pays inchange : {Code} ({Id})", code, id);
                return;
            }

            existing.Code = code;
            existing.Nom = nom;
            existing.Actif = actif;
            existing.ModifierLe = DateTime.UtcNow;
            _logger.LogInformation("Pays mis à jour : {Code} ({Id})", code, id);
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task DeletePaysAsync(Guid id, CancellationToken ct = default) =>
        await DeleteAsync<Pays>(id, ct);

    public async Task UpsertPaysFromJsonAsync(Guid id, string payloadJson, CancellationToken ct = default)
    {
        var pays = Deserialize<Pays>(payloadJson);
        await UpsertPaysAsync(id, pays.Code, pays.Nom, pays.Actif, ct);
    }

    private static TEntity Deserialize<TEntity>(string payloadJson)
        where TEntity : class =>
        JsonSerializer.Deserialize<TEntity>(payloadJson, JsonOptions)
        ?? throw new InvalidOperationException($"Payload JSON invalide pour {typeof(TEntity).Name}.");

    private async Task<TEntity?> FindExistingByUniqueIndexAsync<TEntity>(
        DbSet<TEntity> set,
        TEntity incoming,
        CancellationToken ct)
        where TEntity : class
    {
        var entityType = _db.Model.FindEntityType(typeof(TEntity));
        if (entityType is null)
            return null;

        foreach (var index in entityType.GetIndexes().Where(index => index.IsUnique && index.Properties.Count == 1))
        {
            var property = index.Properties[0];
            var propertyInfo = property.PropertyInfo;
            if (propertyInfo is null || IsAuditProperty(property.Name))
                continue;

            var value = propertyInfo.GetValue(incoming);
            if (value is null)
                continue;

            var existing = await FindByPropertyAsync(set, property.Name, property.ClrType, value, ct);
            if (existing is not null)
                return existing;
        }

        return null;
    }

    private static Task<TEntity?> FindByPropertyAsync<TEntity>(
        IQueryable<TEntity> query,
        string propertyName,
        Type propertyType,
        object value,
        CancellationToken ct)
        where TEntity : class
    {
        var parameter = Expression.Parameter(typeof(TEntity), "entity");
        var property = Expression.Call(
            typeof(EF),
            nameof(EF.Property),
            [propertyType],
            parameter,
            Expression.Constant(propertyName));
        var expected = Expression.Constant(value, propertyType);
        var predicate = Expression.Lambda<Func<TEntity, bool>>(
            Expression.Equal(property, expected),
            parameter);

        return query.FirstOrDefaultAsync(predicate, ct);
    }

    private bool HasMeaningfulChanges<TEntity>(TEntity existing, TEntity incoming)
        where TEntity : class
    {
        var entry = _db.Entry(existing);

        foreach (var property in entry.Metadata.GetProperties())
        {
            if (property.IsShadowProperty() || property.IsKey() || IsAuditProperty(property.Name))
                continue;

            var propertyInfo = property.PropertyInfo;
            if (propertyInfo is null)
                continue;

            var currentValue = entry.Property(property.Name).CurrentValue;
            var incomingValue = propertyInfo.GetValue(incoming);

            if (!Equals(currentValue, incomingValue))
                return true;
        }

        return false;
    }

    private void ApplyMeaningfulValues<TEntity>(TEntity existing, TEntity incoming)
        where TEntity : class
    {
        var entry = _db.Entry(existing);

        foreach (var property in entry.Metadata.GetProperties())
        {
            if (property.IsShadowProperty() || property.IsKey() || IsAuditProperty(property.Name))
                continue;

            var propertyInfo = property.PropertyInfo;
            if (propertyInfo is null)
                continue;

            entry.Property(property.Name).CurrentValue = propertyInfo.GetValue(incoming);
        }
    }

    private static bool IsAuditProperty(string propertyName) =>
        propertyName is nameof(BaseModel.CreerLe)
            or nameof(BaseModel.ModifierLe)
            or nameof(BaseModel.CreerPar)
            or nameof(BaseModel.ModifierPar);

    private static void SetEntityId<TEntity>(TEntity entity, Guid id)
    {
        var idProperty = typeof(TEntity).GetProperty("Id");
        if (idProperty?.PropertyType == typeof(Guid) && idProperty.CanWrite)
            idProperty.SetValue(entity, id);
    }

    private static void NormalizeAuditFields<TEntity>(TEntity entity)
    {
        if (entity is not BaseModel audit) return;

        if (audit.CreerLe == default)
            audit.CreerLe = DateTime.UtcNow;
        audit.ModifierLe ??= DateTime.UtcNow;
    }
}
