using DeclarationImportationService.Domain.Constants;
using DeclarationImportationService.Domain.Models;

namespace DeclarationImportationService.Domain.Helpers;

public static class DossierEtatHelper
{
    public static bool IsSoumis(Dossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);

        return dossier.Etat == DossierEtatCodes.SoumisLegacy;
    }

    public static void SetBrouillon(Dossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        dossier.Etat = DossierEtatCodes.BrouillonLegacy;
    }

    public static void SetSoumis(Dossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        dossier.Etat = DossierEtatCodes.SoumisLegacy;
    }
}
