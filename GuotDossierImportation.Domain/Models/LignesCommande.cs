namespace GuotDossierImportation.Domain.Models; 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuotDossierImportation.Domain.Commons;
using System.ComponentModel.Design;

public class LignesCommande: BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    [Required]
    [Column("CommandeId")]
    public Guid CommandeId { get; set; }
    [ForeignKey("CommandeId")]
    public Commande Commande { get; set; }

    [Required]
    public int NoLigne { get; set; }

    [Required]
    [Column("PositionTarifaire")]
    public int PositionTarifaire { get; set; }

    [Required]
    [Column("Désignation", TypeName = "nvarchar(250)")]
    public string Designation { get; set; }

    [Required]
    [Column("Marque", TypeName = "nvarchar(250)")]
    public string Marque { get; set; }

    [Required]
    [Column("Colisage", TypeName = "nvarchar(250)")]
    public string Colisage { get; set; }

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
    public int? UniteStatistique { get; set; }

    [Column("PaysOrigne")]
    public int? PaysOrigne { get; set; }
}
