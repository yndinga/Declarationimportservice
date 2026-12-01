namespace DeclarationImportationService.Utilities;
using DeclarationImportationService.Domain.Constants;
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

    /// <param name="regime">PrÃ©fixe du rÃ©gime : DI ou ASI.</param>
    /// <param name="suffixe">Code du module : AR (AÃ©rien), MA (Maritime), RO (Routier), FL (Fluvial)</param>
    public async Task<string> GenerateDossierNumberAsync(string regime, string suffixe)
    {
        // RÃ©cupÃ©rer le dernier dossier enregistrÃ© (sÃ©quence de numÃ©rotation partagÃ©e entre rÃ©gimes)
        var dernierDossier = await _repository.GetLastDossierAsync();

        int dernierNumero = 0;

        if (dernierDossier != null && !string.IsNullOrEmpty(dernierDossier.NoDossier))
        {
            // Extraire le numÃ©ro Ã  partir du format DI-XXXXXX-MA ou ASI-XXXXXX-MA
            var segments = dernierDossier.NoDossier.Split('-');
            if (segments.Length == 3 && int.TryParse(segments[1], out int numero))
            {
                dernierNumero = numero;
            }
        }

        // IncrÃ©menter le dernier numÃ©ro pour gÃ©nÃ©rer le nouveau
        int nouveauNumero = dernierNumero + 1;

        // VÃ©rifier si le numÃ©ro existe dÃ©jÃ 
        string nouveauNumeroDossier = $"{regime}-{nouveauNumero:D6}-{suffixe}";
        bool numeroExiste = await NumeroExisteAsync(nouveauNumeroDossier);

        // Si le numÃ©ro existe dÃ©jÃ , on incrÃ©mente jusqu'Ã  trouver un numÃ©ro unique
        while (numeroExiste)
        {
            nouveauNumero++;
            nouveauNumeroDossier = $"{regime}-{nouveauNumero:D6}-{suffixe}";
            numeroExiste = await NumeroExisteAsync(nouveauNumeroDossier);
        }

        // Retourner le nouveau numÃ©ro au format requis
        return nouveauNumeroDossier;
    }

    public async Task<string> GenerateDossierNumberAndUpdateStatusAsync(Dossier dossier)
    {
        // RÃ©cupÃ©rer le mode de transport depuis la table Dossier
        string? codeModeDeTransport = dossier.ModeDeTransport?.Trim();
        if (string.IsNullOrWhiteSpace(codeModeDeTransport))
            throw new InvalidOperationException("Le mode de transport du dossier est requis pour gÃ©nÃ©rer le numÃ©ro de dÃ©claration.");

        string suffixe = codeModeDeTransport.ToUpperInvariant() switch
        {
            "AR" or "AERIEN" => "AR",
            "MA" or "MARITIME" => "MA",
            "RO" or "ROUTIER" => "RO",
            "FL" or "FLUVIAL" => "FL",
            "MM" or "MULTIMODAL" => "MM",
            _ => throw new InvalidOperationException($"Mode de transport '{codeModeDeTransport}' non reconnu. Valeurs attendues : AR, MA, RO, FL, MM (ou AERIEN, MARITIME, ROUTIER, FLUVIAL, MULTIMODAL).")
        };

        string codeRegime = dossier.Regime?.Trim().ToUpperInvariant() ?? DossierRegimeCodes.DI;
        string regime = codeRegime switch
        {
            DossierRegimeCodes.DI => DossierRegimeCodes.DI,
            DossierRegimeCodes.ASI => DossierRegimeCodes.ASI,
            _ => throw new InvalidOperationException($"RÃ©gime '{dossier.Regime}' non reconnu. Valeurs attendues : DI, ASI.")
        };

        var nouveauNumero = await GenerateDossierNumberAsync(regime, suffixe);

        // Mettre Ã  jour le numÃ©ro et l'Ã©tat du dossier
        dossier.NoDossier = nouveauNumero;
        dossier.Etat = DossierEtatCodes.SoumisLegacy;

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
            return false; // Le dossier n'existe pas, le numÃ©ro est disponible
        }
    }
}

