using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("PositionTarifaires")]
public class PositionTarifaire : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(11)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public Guid? CategorieId { get; set; }
    public Guid? UniteStatistiqueId { get; set; }

    /// <summary>Régime associé à la position tarifaire : DI ou ASI.</summary>
    [Required]
    [MaxLength(10)]
    public string Regime { get; set; } = "DI";

    public bool Actif { get; set; } = true;

    [ForeignKey(nameof(CategorieId))]
    public virtual CategorieTarifaire? Categorie { get; set; }

    [ForeignKey(nameof(UniteStatistiqueId))]
    public virtual UniteStatistique? UniteStatistique { get; set; }
}
