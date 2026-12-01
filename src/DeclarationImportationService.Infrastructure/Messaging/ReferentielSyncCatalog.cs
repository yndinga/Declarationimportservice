using DeclarationImportationService.Domain.Models.Referentiel;

namespace DeclarationImportationService.Infrastructure.Messaging;

public sealed record ReferentielSyncEntry(string ApiRoute, Type LocalType);

public static class ReferentielSyncCatalog
{
    public static IReadOnlyList<ReferentielSyncEntry> All { get; } =
    [
        new("pays", typeof(Pays)),
        new("aeroports", typeof(Aeroport)),
        new("bureauxdouanes", typeof(BureauDouanes)),
        new("carnetadresses", typeof(CarnetAdresse)),
        new("categorietarifaires", typeof(CategorieTarifaire)),
        new("chapitretarifaires", typeof(ChapitreTarifaire)),
        new("corridors", typeof(Corridor)),
        new("departements", typeof(Departement)),
        new("devises", typeof(Devise)),
        new("etats", typeof(Etat)),
        new("divisiontarifaires", typeof(DivisionTarifaire)),
        new("incoterms", typeof(Incoterm)),
        new("incotermsmodedetransports", typeof(IncotermModule)),
        new("modalitespaiements", typeof(ModalitesPaiements)),
        new("modedetransports", typeof(ModeDeTransport)),
        new("ports", typeof(Port)),
        new("positiontarifaires", typeof(PositionTarifaire)),
        new("relationsfournisseurs", typeof(RelationFournisseur)),
        new("routes", typeof(Route)),
        new("routenationales", typeof(RouteNationale)),
        new("sections", typeof(Section)),
        new("sectiontarifaires", typeof(SectionTarifaire)),
        new("tauxdechanges", typeof(TauxDeChange)),
        new("troncons", typeof(Troncon)),
        new("typetransports", typeof(TypeTransport)),
        new("unitedechargements", typeof(UniteDeChargement)),
        new("unitestatistiques", typeof(UniteStatistique))
    ];
}
