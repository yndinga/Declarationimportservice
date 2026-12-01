namespace DeclarationImportationService.Domain.Models;

using DeclarationImportationService.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>Metadonnees d'un fichier stocke dans MinIO et rattache a un dossier.</summary>
[Table("Documents")]
public class Document : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    public Guid DossierId { get; set; }

    [ForeignKey(nameof(DossierId))]
    public Dossier? Dossier { get; set; }

    [Column(TypeName = "datetime2(0)")]
    public DateTime Date { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(100)]
    public string Reference { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string TypeDocument { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    [Column("ObjectKey")]
    public string ObjectKey { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ContentType { get; set; }

    [Column("FileSize")]
    public long? FileSize { get; set; }
}
