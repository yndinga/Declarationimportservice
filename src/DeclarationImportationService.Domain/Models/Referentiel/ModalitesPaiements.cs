using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("ModalitesPaiements")]
public class ModalitesPaiements : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    public int? LegacyId { get; set; }

    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public DateTime? ValideDe { get; set; }

    public bool Actif { get; set; } = true;
}
