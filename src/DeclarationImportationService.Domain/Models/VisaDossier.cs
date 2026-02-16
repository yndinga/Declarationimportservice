namespace DeclarationImportationService.Domain.Models;

using DeclarationImportationService.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class VisaDossier : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ID { get; set; }

    public required Guid DossierId { get; set; }
    [ForeignKey(nameof(DossierId))]
    public Dossier? Dossier { get; set; }

    /// <summary>Code du partenaire (référence au microservice Partenaires externe).</summary>
    [Column(TypeName = "nvarchar(250)")]
    public string? Partenaire { get; set; }

    /// <summary>Organisation du partenaire (peut être résolue via le microservice Partenaires).</summary>
    [Column(TypeName = "nvarchar(250)")]
    public string? Organisation { get; set; }

    public bool VisaOK { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? Message { get; set; }

    [Column(TypeName = "nvarchar(500)")]
    public string? Licence { get; set; }

    [Column(TypeName = "datetime2(0)")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "nvarchar(max)")]
    public string? VisaContenue { get; set; }
}
