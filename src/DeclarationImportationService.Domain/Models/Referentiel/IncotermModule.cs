using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DeclarationImportationService.Domain.Commons;

namespace DeclarationImportationService.Domain.Models.Referentiel;

/// <summary>Table de liaison many-to-many entre Incoterms et modes de transport.</summary>
[Table("IncotermsModeDeTransports")]
public class IncotermModule : BaseModel
{
    [Key]
    public Guid Id { get; set; }

    public Guid ModeDeTransportId { get; set; }
    public Guid IncotermId { get; set; }

    [ForeignKey(nameof(ModeDeTransportId))]
    public virtual ModeDeTransport? ModeDeTransport { get; set; }

    [ForeignKey(nameof(IncotermId))]
    public virtual Incoterm? Incoterm { get; set; }
}
