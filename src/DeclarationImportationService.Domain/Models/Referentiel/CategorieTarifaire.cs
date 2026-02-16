using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("CategoriesTarifaires")]
public class CategorieTarifaire : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public Guid? ChapitreId { get; set; }

    public bool Actif { get; set; } = true;

    [ForeignKey(nameof(ChapitreId))]
    public virtual ChapitreTarifaire? Chapitre { get; set; }
}
