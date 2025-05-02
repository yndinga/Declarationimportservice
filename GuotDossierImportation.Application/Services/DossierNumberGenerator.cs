namespace GuotDossierImportation.Utilities; 
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using System;
using System.Threading.Tasks;


public class DossierNumberGenerator
{
    private readonly IDossierRepository _repository;

    public DossierNumberGenerator(IDossierRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository)); ;
    }

    public async Task<string> GenerateDossierNumberAsync(int module)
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

        // Déterminer le suffixe en fonction du module
        string suffixe = module switch
        {
            100 => "AR",
            101 => "MA",
            102 => "RO",
            103 => "FL",
            _ => "MA" // Par défaut, si le module ne correspond pas à l'un des cas
        };

        // Vérifier si le numéro existe déjà
        string nouveauNumeroDossier = $"DI-{nouveauNumero:D6}-{suffixe}";
        var dossierExistant = await _repository.GetByNoAsync(nouveauNumeroDossier);
        
        // Si le numéro existe déjà, on incrémente jusqu'à trouver un numéro unique
        while (dossierExistant != null)
        {
            nouveauNumero++;
            nouveauNumeroDossier = $"DI-{nouveauNumero:D6}-{suffixe}";
            dossierExistant = await _repository.GetByNoAsync(nouveauNumeroDossier);
        }

        // Retourner le nouveau numéro au format requis
        return nouveauNumeroDossier;
    }

    public async Task<string> GenerateDossierNumberAndUpdateStatusAsync(Dossier dossier)
    {
        // Générer le nouveau numéro
        var moduleId = (int)(dossier.Module.ToByteArray()[15] & 0xFF);
        var nouveauNumero = await GenerateDossierNumberAsync(moduleId);

        // Mettre à jour le numéro et l'état du dossier
        dossier.NoDossier = nouveauNumero;
        dossier.Etat = 79; // État "Soumis"

        // Sauvegarder les modifications
        await _repository.UpdateAsync(dossier);

        return nouveauNumero;
    }
}
