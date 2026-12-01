using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

[Table("CarnetAdresses")]
public class CarnetAdresse : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Organisation { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? NIU { get; set; }

    [Required]
    [MaxLength(255)]
    public string Adresse { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Pays { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Coordonnees { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string RaisonSociale { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? NoRC { get; set; }

    [MaxLength(100)]
    public string? NoCodeActivite { get; set; }

    public bool Actif { get; set; } = true;
}
