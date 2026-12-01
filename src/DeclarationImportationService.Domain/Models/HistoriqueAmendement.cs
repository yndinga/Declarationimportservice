namespace DeclarationImportationService.Domain.Models;

using DeclarationImportationService.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class HistoriqueAmendement : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    public Guid AmendementId { get; set; }
    [ForeignKey(nameof(AmendementId))]
    public Amendement? Amendement { get; set; }

    [Column(TypeName = "nvarchar(100)")]
    public string Action { get; set; } = string.Empty;

    [Column(TypeName = "nvarchar(250)")]
    public string? Champ { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? AncienneValeur { get; set; }

    [Column(TypeName = "nvarchar(max)")]
    public string? NouvelleValeur { get; set; }

    [Column(TypeName = "nvarchar(250)")]
    public string? Auteur { get; set; }

    [Column(TypeName = "datetime2(0)")]
    public DateTime DateAction { get; set; } = DateTime.UtcNow;
}
