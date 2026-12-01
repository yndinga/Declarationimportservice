namespace DeclarationImportationService.Domain.Models;

using DeclarationImportationService.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Amendement : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    public Guid DossierId { get; set; }
    [ForeignKey(nameof(DossierId))]
    public Dossier? Dossier { get; set; }

    [MaxLength(50)]
    public string? NumeroAmendement { get; set; }

    [Column(TypeName = "nvarchar(50)")]
    public string TypeAmendement { get; set; } = string.Empty;

    public int Etat { get; set; } = 42;

    [Column(TypeName = "nvarchar(1000)")]
    public string? Motif { get; set; }

    [Column(TypeName = "nvarchar(2000)")]
    public string? Observation { get; set; }

    public int? Prorogation { get; set; }

    [Column(TypeName = "datetime2(0)")]
    public DateTime DateDemande { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "datetime2(0)")]
    public DateTime? DateValidation { get; set; }

    public AncienDossier? AncienDossier { get; set; }
    public ICollection<HistoriqueAmendement> Historiques { get; set; } = new List<HistoriqueAmendement>();
    public ICollection<VisaAmendement> VisaAmendements { get; set; } = new List<VisaAmendement>();
}


