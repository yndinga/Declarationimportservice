namespace DeclarationImportationService.Utilities; 
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using System;
using System.Threading.Tasks;


public class DossierNumberGenerator
{
    private readonly IDossierRepository _repository;

    public DossierNumberGenerator(IDossierRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository)); ;
    }

    /// <param name="suffixe">Code du module : AR (Aérien), MA (Maritime), RO (Routier), FL (Fluvial)</param>
    public async Task<string> GenerateDossierNumberAsync(string suffixe)
    {
        // Récupérer le dernier dossier enregistré
        var dernierDossier = await _repository.GetLastDossierAsync();

        int dernierNumero = 0;

        if (dernierDossier != null && !string.IsNullOrEmpty(dernierDossier.NoDossier))
        {
            // Extraire le numéro à partir du format DI-XXXXXX-MA
            var segments = dernierDossier.NoDossier.Split('-');
            if (segments.Length == 3 && int.TryParse(segments[1], out int numero))
            {
                dernierNumero = numero;
            }
        }

        // Incrémenter le dernier numéro pour générer le nouveau
        int nouveauNumero = dernierNumero + 1;

        // Vérifier si le numéro existe déjà
        string nouveauNumeroDossier = $"DI-{nouveauNumero:D6}-{suffixe}";
        bool numeroExiste = await NumeroExisteAsync(nouveauNumeroDossier);
        
        // Si le numéro existe déjà, on incrémente jusqu'à trouver un numéro unique
        while (numeroExiste)
        {
            nouveauNumero++;
            nouveauNumeroDossier = $"DI-{nouveauNumero:D6}-{suffixe}";
            numeroExiste = await NumeroExisteAsync(nouveauNumeroDossier);
        }

        // Retourner le nouveau numéro au format requis
        return nouveauNumeroDossier;
    }

    public async Task<string> GenerateDossierNumberAndUpdateStatusAsync(Dossier dossier)
    {
        // Récupérer le Module depuis la table Dossier
        string? codeModule = dossier.Module?.Trim();
        if (string.IsNullOrWhiteSpace(codeModule))
            throw new InvalidOperationException("Le module du dossier est requis pour générer le numéro de déclaration.");

        string suffixe = codeModule.ToUpperInvariant() switch
        {
            "AR" or "AERIEN" => "AR",
            "MA" or "MARITIME" => "MA",
            "RO" or "ROUTIER" => "RO",
            "FL" or "FLUVIAL" => "FL",
            _ => throw new InvalidOperationException($"Module '{codeModule}' non reconnu. Valeurs attendues : AR, MA, RO, FL (ou AERIEN, MARITIME, ROUTIER, FLUVIAL).")
        };
        var nouveauNumero = await GenerateDossierNumberAsync(suffixe);

        // Mettre à jour le numéro et l'état du dossier
        dossier.NoDossier = nouveauNumero;
        dossier.Etat = 79; // État "Soumis"

        // Sauvegarder les modifications
        await _repository.UpdateAsync(dossier);

        return nouveauNumero;
    }

    private async Task<bool> NumeroExisteAsync(string numeroDossier)
    {
        try
        {
            await _repository.GetByNoAsync(numeroDossier);
            return true; // Le dossier existe
        }
        catch (KeyNotFoundException)
        {
            return false; // Le dossier n'existe pas, le numéro est disponible
        }
    }
}
