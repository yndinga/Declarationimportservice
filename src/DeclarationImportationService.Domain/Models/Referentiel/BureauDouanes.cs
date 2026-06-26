using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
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

    public Guid? ModeDeTransportId { get; set; }

    [NotMapped]
    [JsonPropertyName("moduleId")]
    public Guid? ModuleId
    {
        get => ModeDeTransportId;
        set => ModeDeTransportId = value;
    }

    public bool Actif { get; set; } = true;

    [ForeignKey(nameof(ModeDeTransportId))]
    public virtual ModeDeTransport? ModeDeTransport { get; set; }

    [NotMapped]
    [JsonIgnore]
    public virtual ModeDeTransport? Module
    {
        get => ModeDeTransport;
        set => ModeDeTransport = value;
    }
}
