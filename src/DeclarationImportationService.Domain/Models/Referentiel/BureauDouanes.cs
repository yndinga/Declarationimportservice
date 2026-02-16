using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("BureauxDouanes")]
public class BureauDouanes : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public Guid? ModuleId { get; set; }

    public bool Actif { get; set; } = true;

    [ForeignKey(nameof(ModuleId))]
    public virtual Module? Module { get; set; }
}
