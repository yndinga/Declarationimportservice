using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace DeclarationImportationService.Infrastructure.Data;

/// <summary>
/// Génère un nouveau Guid pour la propriété Id des entités référentiel à l'insertion.
/// </summary>
public sealed class ReferentielGuidValueGenerator : ValueGenerator<Guid>
{
    public override Guid Next(EntityEntry entry) => Guid.NewGuid();
    public override bool GeneratesTemporaryValues => false;
}
