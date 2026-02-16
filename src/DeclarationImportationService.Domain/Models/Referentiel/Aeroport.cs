using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("Aeroports")]
public class Aeroport : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    public Guid? PaysId { get; set; }

    public bool Actif { get; set; } = true;

    [ForeignKey(nameof(PaysId))]
    public virtual Pays? Pays { get; set; }
}
