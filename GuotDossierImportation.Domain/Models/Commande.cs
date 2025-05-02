namespace GuotDossierImportation.Domain.Models; 
using GuotDossierImportation.Domain.Commons;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Commande: BaseModel
{
    [Key][DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }
    public required Guid DossierId { get; set; }
    [ForeignKey("DossierId")]
    public Dossier Dossier { get; set; }
    [Column(TypeName = "nvarchar(250)")] 
    public required string NoFacture { get; set; }

    [Column(TypeName = "nvarchar(250)")] 
    public required string Intitule { get; set; }
    public required Guid Incoterm { get; set; }
    public required Guid Devise { get; set; }
    public required Guid PaysProvenance { get; set; }
    public required Guid PaysDebarquement { get; set; }
    public required Guid PaysDestination { get; set; }
    [Column(TypeName = "nvarchar(250)")]
    public required string DestinationFinale { get; set; }
    public required Guid RelationsFournisseur { get; set; }
    public required Guid BureauDedouanement { get; set; }
    public required Guid DomicilBanque { get; set; }
    [Column(TypeName = "nvarchar(250)")]
    public required string DomicilNoCompte { get; set; }
    public decimal? FretDevise { get; set; }
    public long? FretFCFA { get; set; }
    public decimal? AssuranceDevise { get; set; }
    public long? AssuranceFCFA { get; set; }
    public decimal? AutresChargesDevise { get; set; }
    public long? AutresChargesFCFA { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? MasseBrute { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? MasseNette { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? ValeurDevise { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? ValeurFCFA { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal? Volume { get; set; }

    public Maritime? Maritime { get; set; } = null;
    public Aerien? Aerien { get; set; } = null;
    public Routier? Routier { get; set; } = null;
    public Fluvial? Fluvial { get; set; } = null;
    public ICollection<LignesCommande> LignesCommandes { get; set; } = new List<LignesCommande>();
}
