namespace DeclarationImportationService.Domain.Interfaces;

/// <summary>
/// Accès au référentiel des incoterms (vérification d'existence par code).
/// </summary>
public interface IIncotermRepository
{
    /// <summary>
    /// Indique si un incoterm existe dans le référentiel pour le code donné (ex: FOB, CIF).
    /// </summary>
    Task<bool> ExistsByCodeAsync(string code);
}
