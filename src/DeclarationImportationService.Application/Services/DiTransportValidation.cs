using DeclarationImportationService.Application.Interfaces;

namespace DeclarationImportationService.Application.Services;

internal static class DiTransportValidation
{
    internal static async Task<string?> ValidateSecondaryAsync(
        IReferentielValidator referentiel, string primary, string? secondary,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(secondary))
            return null;

        var code = secondary.Trim().ToUpperInvariant();
        if (primary.Trim().ToUpperInvariant() is "MM" or "MULTIMODAL" ||
            code is "MM" or "MULTIMODAL" ||
            string.Equals(primary.Trim(), code, StringComparison.OrdinalIgnoreCase) ||
            !await referentiel.ModuleExistsAsync(code, cancellationToken))
        {
            throw new ArgumentException("Le mode secondaire doit être un mode concret du référentiel, différent du mode principal.");
        }

        return code;
    }
}