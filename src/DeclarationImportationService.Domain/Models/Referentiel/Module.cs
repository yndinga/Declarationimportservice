using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

/// <summary>Modes de transport (table Modules).</summary>
[Table("Modules")]
public class Module : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(3)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    public bool Actif { get; set; } = true;
}
