namespace DeclarationImportationService.Domain.Models;

using DeclarationImportationService.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class VisaAmendement : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    public Guid AmendementId { get; set; }
    [ForeignKey(nameof(AmendementId))]
    public Amendement? Amendement { get; set; }

    [Column(TypeName = "nvarchar(250)")]
    public string? Partenaire { get; set; }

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
