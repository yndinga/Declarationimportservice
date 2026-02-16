using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("Incoterms")]
public class Incoterm : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;

    public bool Actif { get; set; } = true;

    /// <summary>Liaison many-to-many avec Modules via la table IncotermsModules.</summary>
    public ICollection<IncotermModule> IncotermModules { get; set; } = new List<IncotermModule>();
}
