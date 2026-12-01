namespace DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Commons;
using DeclarationImportationService.Domain.Models.Referentiel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Commande : BaseModel
{
    [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }
    public required Guid DossierId { get; set; }
    [ForeignKey("DossierId")]
    public Dossier? Dossier { get; set; }
    [Column(TypeName = "nvarchar(250)")] 
    public required string NoFacture { get; set; }

    [Column(TypeName = "nvarchar(250)")] 
    public required string Intitule { get; set; }
    public required string Incoterm { get; set; }

    // Code de la devise (ex: EUR, USD, XOF)
    // On ne modifie pas la structure de la table Commande : la colonne existante est utilisée telle quelle
    public required string Devise { get; set; }

    public required string PaysProvenance { get; set; }
    public required string PaysDebarquement { get; set; }
    public required string PaysDestination { get; set; }
    [Column(TypeName = "nvarchar(250)")]
    public required string DestinationFinale { get; set; }
    public required string RelationsFournisseur { get; set; }
    public required string BureauDouane { get; set; }
    [Column(TypeName = "nvarchar(20)")]
    public string? UniteDeChargement { get; set; }
    [Column(TypeName = "nvarchar(250)")]
    public required string MotifTransaction { get; set; }
    [Column(TypeName = "nvarchar(250)")]
    public string? ModalitesPaiement { get; set; }
    [Column(TypeName = "nvarchar(250)")]
    public required string EcheanceTransfert { get; set; }
    public required string DomicilBanque { get; set; }
    [Column(TypeName = "nvarchar(250)")]
    public string? DomicilAgence { get; set; }
    [Column(TypeName = "nvarchar(250)")]
    public required string DomicilNoCompte { get; set; }
    public decimal? FretDevise { get; set; }
    public decimal? FretFCFA { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public decimal? AssuranceFCFA { get; set; }
    public decimal? AutresChargesDevise { get; set; }
    public decimal? AutresChargesFCFA { get; set; }

    // Ces champs sont calculés automatiquement par le trigger SQL trg_UpdateCommandeTotals
    // Ils sont persistés dans la base de données pour être disponibles lors d'un SELECT direct
    public decimal? MasseBrute { get; set; }

    public decimal? MasseNette { get; set; }

    public decimal? ValeurDevise { get; set; }

    public decimal? ValeurFCFA { get; set; }

    public decimal? Volume { get; set; }

    public Maritime? Maritime { get; set; }
    public Aerien? Aerien { get; set; }
    public Routier? Routier { get; set; }
    public Fluvial? Fluvial { get; set; }
    public ICollection<LignesCommande> LignesCommandes { get; set; } = new List<LignesCommande>();

    // Référentiel (liaisons par code / clé existante)
    public Devise? DeviseRef { get; set; }
    public Incoterm? IncotermRef { get; set; }
    public Pays? PaysProvenanceRef { get; set; }
    public Pays? PaysDebarquementRef { get; set; }
    public Pays? PaysDestinationRef { get; set; }
    public BureauDouanes? BureauDouaneRef { get; set; }
    public UniteDeChargement? UniteDeChargementRef { get; set; }
}
