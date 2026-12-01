namespace DeclarationImportationService.Domain.Constants;

/// <summary>
/// Codes ecran synchronises depuis ReferentielService (table Etats.CodeEcran).
/// Les valeurs legacy int sont conservees pour compatibilite avec l'existant.
/// </summary>
public static class DossierEtatCodes
{
    public const string Brouillon = "42";
    public const string Signe = "50";
    public const string Soumis = "79";
    public const string ModificationDemandee = "66";
    public const string ModificationSoumise = "68";
    public const string EnCoursAmendement = "57";
    public const string Refuse = "80";
    public const string RefuseSecondaire = "55";

    public const int BrouillonLegacy = 42;
    public const int SigneLegacy = 50;
    public const int SoumisLegacy = 79;
    public const int ModificationDemandeeLegacy = 66;
    public const int ModificationSoumiseLegacy = 68;
    public const int EnCoursAmendementLegacy = 57;
    public const int RefuseLegacy = 80;
    public const int RefuseSecondaireLegacy = 55;
}
