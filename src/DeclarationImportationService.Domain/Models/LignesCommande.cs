namespace DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Commons;
using DeclarationImportationService.Domain.Models.Referentiel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class LignesCommande : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    [Column("CommandeId")]
    public Guid CommandeId { get; set; }
    [ForeignKey("CommandeId")]
    public Commande? Commande { get; set; }

    [Required]
    public int NoLigne { get; set; }

    [Required]
    [MaxLength(11)]
    [Column("PositionTarifaire", TypeName = "nvarchar(11)")]
    public string PositionTarifaire { get; set; } = string.Empty;

    [Required]
    [Column("Désignation", TypeName = "nvarchar(250)")]
    public string Designation { get; set; } = null!;

    [Required]
    [Column("Marque", TypeName = "nvarchar(250)")]
    public string Marque { get; set; } = null!;

    [Required]
    [Column("Colisage", TypeName = "nvarchar(250)")]
    public string Colisage { get; set; } = null!;

    [Column("MasseBrute", TypeName = "decimal(18,5)")]
    public decimal? MasseBrute { get; set; }

    [Column("MasseNette", TypeName = "decimal(18,5)")]
    public decimal? MasseNette { get; set; }

    [Column("Volume", TypeName = "decimal(18,5)")]
    public decimal? Volume { get; set; }

    [Column("Quantite", TypeName = "decimal(18,5)")]
    public decimal? Quantite { get; set; }

    [Column("PrixUnitaire", TypeName = "decimal(18,5)")]
    public decimal? PrixUnitaire { get; set; }

    [Column("ValeurDevise", TypeName = "decimal(18,5)")]
    public decimal? ValeurDevise { get; set; }

    [Column("ValeurFCFA", TypeName = "decimal(18,5)")]
    public decimal? ValeurFCFA { get; set; }

    [Column("UniteStatistique")]
    public string? UniteStatistique { get; set; }

    [Column("PaysOrigne")] // Nom de colonne en base (conservé pour compatibilité)
    public string? PaysOrigine { get; set; }

    // Référentiel (liaisons par code)
    public UniteStatistique? UniteStatistiqueRef { get; set; }
    public Pays? PaysOrigineRef { get; set; }
}
