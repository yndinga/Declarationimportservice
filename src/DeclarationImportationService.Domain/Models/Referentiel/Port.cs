using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("Ports")]
public class Port : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Nom { get; set; } = string.Empty;

    public Guid? PaysId { get; set; }

    public bool Actif { get; set; } = true;

    /// <summary>MA = Maritime, FL = Fluvial</summary>
    [MaxLength(2)]
    public string? Type { get; set; }

    [ForeignKey(nameof(PaysId))]
    public virtual Pays? Pays { get; set; }
}
