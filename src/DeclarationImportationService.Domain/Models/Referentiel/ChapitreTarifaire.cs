using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("ChapitreTariffaires")]
public class ChapitreTarifaire : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public Guid? SectionTarifaireId { get; set; }

    public bool Actif { get; set; } = true;

    [ForeignKey(nameof(SectionTarifaireId))]
    public virtual SectionTarifaire? SectionTarifaire { get; set; }
}
