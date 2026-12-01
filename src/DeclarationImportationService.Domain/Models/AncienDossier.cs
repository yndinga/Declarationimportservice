namespace DeclarationImportationService.Domain.Models;

using DeclarationImportationService.Domain.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class AncienDossier : BaseModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    public Guid AmendementId { get; set; }
    [ForeignKey(nameof(AmendementId))]
    public Amendement? Amendement { get; set; }

    public Guid DossierId { get; set; }
    [ForeignKey(nameof(DossierId))]
    public Dossier? Dossier { get; set; }

    [MaxLength(50)]
    public string? NoDossier { get; set; }

    public int SnapshotVersion { get; set; } = 1;

    [Column(TypeName = "nvarchar(max)")]
    public string SnapshotJson { get; set; } = string.Empty;
}
