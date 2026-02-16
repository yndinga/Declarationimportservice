namespace DeclarationImportationService.Application.Interfaces;

/// <summary>
/// Interface pour le service de conversion de devises.
/// L'application fournit le code de la devise (ex: EUR, USD) et le service utilise en interne l'ID
/// pour chercher le taux dans TauxDeChange (DeviseId).
/// </summary>
public interface ICurrencyConversionService
{
    /// <summary>
    /// Obtient le taux de conversion d'une devise source vers une devise cible (ex: FCFA) à partir du code devise.
    /// </summary>
    /// <param name="deviseSource">Code de la devise source (ex: USD, EUR)</param>
    /// <param name="deviseCible">Code de la devise cible (ex: FCFA)</param>
    /// <returns>Le taux de conversion, ou null si la devise ou le taux n'est pas trouvé</returns>
    Task<decimal?> GetConversionRateAsync(string deviseSource, string deviseCible);

    /// <summary>
    /// Calcule la valeur en FCFA à partir d'une valeur dans une devise source.
    /// </summary>
    /// <param name="devise">Code de la devise source (ex: USD, EUR)</param>
    /// <param name="valeurDevise">Valeur dans la devise source</param>
    /// <returns>La valeur convertie en FCFA</returns>
    /// <exception cref="InvalidOperationException">Si la devise n'est pas trouvée ou si le taux est invalide</exception>
    Task<decimal> CalculateValeurFCFAAsync(string devise, decimal valeurDevise);
}

