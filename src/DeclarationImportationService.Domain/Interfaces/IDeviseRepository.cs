namespace DeclarationImportationService.Domain.Interfaces;

/// <summary>
/// Accès au référentiel des devises (vérification d'existence par code).
/// </summary>
public interface IDeviseRepository
{
    /// <summary>
    /// Indique si une devise existe dans le référentiel pour le code donné (ex: EUR, USD, XOF).
    /// </summary>
    Task<bool> ExistsByCodeAsync(string code);
}
