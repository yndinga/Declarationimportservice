using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("Troncons")]
public class Troncon : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;

    public Guid CorridorId { get; set; }
    public Guid RouteId { get; set; }

    public bool Actif { get; set; } = true;

    [ForeignKey(nameof(CorridorId))]
    public virtual Corridor? Corridor { get; set; }

    [ForeignKey(nameof(RouteId))]
    public virtual Route? Route { get; set; }
}
