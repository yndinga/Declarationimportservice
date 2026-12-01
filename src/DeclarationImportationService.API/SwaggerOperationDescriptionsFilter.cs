using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace DeclarationImportationService.API;

/// <summary>
/// Filtre Swagger qui applique Summary et Description à chaque opération à partir du operationId (WithName).
/// </summary>
public class SwaggerOperationDescriptionsFilter : IOperationFilter
{
    private static readonly Dictionary<string, (string Summary, string Description)> OperationDocs = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ServiceStatus"] = ("État du service", "Retourne le statut et la version du microservice déclaration d'importation."),
        ["GetAllCommandes"] = ("Liste des commandes", "Retourne toutes les commandes."),
        ["GetCommande"] = ("Détail d'une commande", "Retourne une commande par son identifiant (GUID)."),
        ["CreateCommande"] = ("Créer une commande", "Crée une nouvelle commande à partir du corps de la requête."),
        ["UpdateCommande"] = ("Modifier une commande", "Met à jour une commande existante par son identifiant."),
        ["DeleteCommande"] = ("Supprimer une commande", "Supprime une commande par son identifiant."),
        ["GetCommandeByDossier"] = ("Commande par dossier", "Retourne la commande associée à un dossier (GUID du dossier)."),
        ["GetAllDossiers"] = ("Liste des dossiers", "Retourne tous les dossiers."),
        ["CreateDossier"] = ("Créer un dossier", "Crée un nouveau dossier à partir du corps de la requête."),
        ["GetDossier"] = ("Détail d'un dossier", "Retourne un dossier par son identifiant (GUID)."),
        ["GetDossierByNumero"] = ("Dossier par numéro", "Retourne un dossier par son numéro (NoDossier)."),
        ["UpdateDossier"] = ("Modifier un dossier", "Met à jour un dossier existant par son identifiant."),
        ["DeleteDossier"] = ("Supprimer un dossier", "Supprime un dossier par son identifiant."),
        ["SoumettreDossier"] = ("Soumettre un dossier", "Soumet un dossier pour traitement et retourne le numéro attribué."),
        ["GetDossiersList"] = ("Liste simplifiée des dossiers", "Retourne une liste légère (ID, NoDossier) de tous les dossiers."),
        ["GetAllLigneCommandes"] = ("Liste des lignes de commande", "Retourne toutes les lignes de commande."),
        ["CreateLigneCommande"] = ("Créer une ligne de commande", "Crée une nouvelle ligne de commande."),
        ["GetLigneCommande"] = ("Détail d'une ligne de commande", "Retourne une ligne de commande par son identifiant."),
        ["UpdateLigneCommande"] = ("Modifier une ligne de commande", "Met à jour une ligne de commande existante."),
        ["DeleteLigneCommande"] = ("Supprimer une ligne de commande", "Supprime une ligne de commande par son identifiant."),
        ["GetReferentielPays"] = ("Liste des pays", "Retourne tous les pays actifs (tri par nom)."),
        ["GetReferentielDepartements"] = ("Liste des départements", "Retourne tous les départements actifs (tri par code)."),
        ["GetReferentielDevises"] = ("Liste des devises", "Retourne toutes les devises actives (tri par code)."),
        ["GetReferentielEtats"] = ("Liste des états", "Retourne tous les états actifs (tri par code écran)."),
        ["GetReferentielModules"] = ("Liste des modes de transport", "Retourne tous les modes de transport actifs (tri par code)."),
        ["GetReferentielIncoterms"] = ("Liste des incoterms", "Retourne tous les incoterms actifs (tri par code)."),
        ["GetReferentielTypeTransports"] = ("Liste des types de transport", "Retourne tous les types de transport actifs (tri par code)."),
        ["GetReferentielUnitesStatistiques"] = ("Liste des unités statistiques", "Retourne toutes les unités statistiques actives (tri par code)."),
        ["GetReferentielUnitesChargement"] = ("Liste des unités de chargement", "Retourne toutes les unités de chargement actives (tri par code)."),
        ["GetReferentielBureauxDouanes"] = ("Liste des bureaux de douanes", "Retourne tous les bureaux de douanes actifs (tri par code)."),
        ["GetReferentielAeroports"] = ("Liste des aéroports", "Retourne tous les aéroports actifs (tri par code)."),
        ["GetReferentielPorts"] = ("Liste des ports", "Retourne tous les ports actifs (tri par code)."),
        ["GetReferentielCorridors"] = ("Liste des corridors", "Retourne tous les corridors actifs (tri par code)."),
        ["GetReferentielSectionsTarifaires"] = ("Liste des sections tarifaires", "Retourne toutes les sections tarifaires actives (tri par code)."),
        ["GetReferentielChapitresTarifaires"] = ("Liste des chapitres tarifaires", "Retourne tous les chapitres tarifaires actifs (tri par code)."),
        ["GetReferentielDivisionsTarifaires"] = ("Liste des divisions tarifaires", "Retourne toutes les divisions tarifaires actives (tri par code)."),
        ["GetReferentielCategoriesTarifaires"] = ("Liste des catégories tarifaires", "Retourne toutes les catégories tarifaires actives (tri par code)."),
        ["GetReferentielPositionsTarifaires"] = ("Liste des positions tarifaires", "Retourne toutes les positions tarifaires actives (tri par code)."),
        ["GetReferentielRoutesNationales"] = ("Liste des routes nationales", "Retourne toutes les routes nationales actives (tri par code)."),
        ["GetReferentielRoutes"] = ("Liste des routes", "Retourne toutes les routes actives (tri par code)."),
        ["GetReferentielSections"] = ("Liste des sections", "Retourne toutes les sections actives (tri par code)."),
        ["GetReferentielTroncons"] = ("Liste des tronçons", "Retourne tous les tronçons actifs (tri par code)."),
        ["GetReferentielTauxDeChange"] = ("Liste des taux de change", "Retourne tous les taux de change actifs (tri par date de validité)."),
        ["GetReferentielCarnetsAdresses"] = ("Liste des carnets d'adresses", "Retourne tous les carnets d'adresses actifs (tri par nom)."),
    };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Correction : ApiDescription n'a pas de propriété OperationId.
        // Utiliser MethodInfo.Name comme fallback si OperationId est null.
        var operationId = operation.OperationId 
            ?? context.MethodInfo?.Name;

        if (!string.IsNullOrEmpty(operationId) && OperationDocs.TryGetValue(operationId, out var doc))
        {
            operation.Summary = doc.Summary;
            operation.Description = doc.Description;
        }
    }
}
